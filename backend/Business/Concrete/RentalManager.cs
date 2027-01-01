using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.Utilities.Results;
using Core.Utilities.Security;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using Microsoft.Extensions.Configuration;

namespace Business.Concrete
{
    public class RentalManager : IRentalService
    {
        // Müşteri bu süreden az kaldıysa kendisi iptal edemez.
        private static readonly TimeSpan CancellationNotice = TimeSpan.FromHours(24);

        private readonly IRentalDal _rentalDal;
        private readonly ICarDal _carDal;
        private readonly IOfficeDal _officeDal;
        private readonly IExtraDal _extraDal;
        private readonly ICustomerDal _customerDal;
        private readonly ICurrentUser _currentUser;
        private readonly decimal _oneWayFee;

        public RentalManager(IRentalDal rentalDal, ICarDal carDal, IOfficeDal officeDal, IExtraDal extraDal,
            ICustomerDal customerDal, ICurrentUser currentUser, IConfiguration configuration)
        {
            _rentalDal = rentalDal;
            _carDal = carDal;
            _officeDal = officeDal;
            _extraDal = extraDal;
            _customerDal = customerDal;
            _currentUser = currentUser;
            _oneWayFee = configuration.GetValue<decimal>("Rental:OneWayFee");
        }

        [SecuredOperation("rental.list,admin")]
        public IDataResult<List<RentalDetailDto>> GetRentalDetails()
        {
            var rentals = _rentalDal.GetRentalDetails();
            rentals.ForEach(r => r.CanCancel = r.Status == RentalStatus.Active);
            return new SuccessDataResult<List<RentalDetailDto>>(rentals);
        }

        [SecuredOperation]
        public IDataResult<List<RentalDetailDto>> GetMine()
        {
            var customer = FindMyCustomer();
            if (customer == null) return new SuccessDataResult<List<RentalDetailDto>>(new List<RentalDetailDto>());

            var rentals = _rentalDal.GetRentalDetails(r => r.CustomerId == customer.Id);
            rentals.ForEach(r => r.CanCancel = CustomerCanCancel(r.Status, r.RentDate));
            return new SuccessDataResult<List<RentalDetailDto>>(rentals);
        }

        [ValidationAspect(typeof(RentalQuoteRequestValidator))]
        public IDataResult<RentalQuoteDto> GetQuote(RentalQuoteRequestDto request)
        {
            var car = _carDal.Get(c => c.Id == request.CarId);
            var error = CheckSelection(car, request);
            if (error != null) return new ErrorDataResult<RentalQuoteDto>(error);

            var quote = Calculate(car, request, out _);
            quote.IsAvailable = _rentalDal.IsCarAvailable(car.Id, request.RentDate, request.ReturnDate);
            return new SuccessDataResult<RentalQuoteDto>(quote);
        }

        [SecuredOperation(Priority = 1)]
        [ValidationAspect(typeof(RentalRequestValidator), Priority = 2)]
        public IDataResult<string> Reserve(RentalRequestDto request)
        {
            var car = _carDal.Get(c => c.Id == request.CarId);
            var error = CheckSelection(car, request) ?? CheckDriver(car, request);
            if (error != null) return new ErrorDataResult<string>(error);

            // Fiyat istemciden alınmaz, her zaman burada hesaplanır.
            var quote = Calculate(car, request, out var extras);
            var rental = new Rental
            {
                Code = CreateCode(),
                CarId = car.Id,
                CustomerId = FindOrAddMyCustomer(request.CompanyName).Id,
                PickupOfficeId = request.PickupOfficeId,
                ReturnOfficeId = request.ReturnOfficeId,
                RentDate = request.RentDate,
                ReturnDate = request.ReturnDate,
                CreatedAt = DateTime.Now,
                TotalPrice = quote.Total,
                DriverName = request.DriverName.Trim(),
                DriverPhone = request.DriverPhone.Trim()
            };

            return _rentalDal.TryReserve(rental, extras)
                ? new SuccessDataResult<string>(rental.Code, Messages.RentalAdded)
                : new ErrorDataResult<string>(Messages.CarNotAvailable);
        }

        [SecuredOperation]
        public IResult Cancel(int rentalId)
        {
            var rental = _rentalDal.Get(r => r.Id == rentalId);
            var isAdmin = _currentUser.IsInRole("admin");
            // Başkasının rezervasyonu için de "bulunamadı" denir, var olduğu belli edilmez.
            if (rental == null || (!isAdmin && rental.CustomerId != FindMyCustomer()?.Id))
            {
                return new ErrorResult(Messages.RentalNotFound);
            }

            var canCancel = isAdmin
                ? rental.Status == RentalStatus.Active
                : CustomerCanCancel(rental.Status, rental.RentDate);
            if (!canCancel) return new ErrorResult(Messages.RentalCannotBeCancelled);

            rental.Status = RentalStatus.Cancelled;
            _rentalDal.Update(rental);
            return new SuccessResult(Messages.RentalCancelled);
        }

        [SecuredOperation("rental.complete,admin")]
        public IResult Complete(int rentalId)
        {
            var rental = _rentalDal.Get(r => r.Id == rentalId);
            if (rental == null) return new ErrorResult(Messages.RentalNotFound);
            if (rental.Status != RentalStatus.Active || rental.RentDate > DateTime.Now)
            {
                return new ErrorResult(Messages.RentalCannotBeCompleted);
            }

            // Araç erken geldiyse kalan günler yeniden kiralanabilir olsun.
            if (rental.ReturnDate == null || rental.ReturnDate > DateTime.Now) rental.ReturnDate = DateTime.Now;
            rental.Status = RentalStatus.Completed;
            _rentalDal.Update(rental);
            return new SuccessResult(Messages.RentalCompleted);
        }

        private static bool CustomerCanCancel(string status, DateTime rentDate) =>
            status == RentalStatus.Active && rentDate - DateTime.Now >= CancellationNotice;

        private string CheckSelection(Car car, RentalQuoteRequestDto request)
        {
            if (car == null) return Messages.CarNotFound;

            var officeIds = new[] { request.PickupOfficeId, request.ReturnOfficeId }.Distinct().ToList();
            if (_officeDal.GetAll(o => officeIds.Contains(o.Id)).Count != officeIds.Count) return Messages.OfficeNotFound;

            var extras = _extraDal.GetAll();
            var extrasValid = request.Extras.All(selection =>
                extras.Any(e => e.Id == selection.ExtraId && selection.Quantity >= 1 && selection.Quantity <= e.MaxQuantity));
            return extrasValid ? null : Messages.ExtraInvalid;
        }

        private static string CheckDriver(Car car, RentalRequestDto request)
        {
            var rentDay = DateOnly.FromDateTime(request.RentDate);
            if (request.DriverBirthDate.AddYears(car.MinDriverAge) > rentDay)
            {
                return $"Bu araç için sürücünün en az {car.MinDriverAge} yaşında olması gerekir.";
            }
            if (request.DriverLicenseDate.AddYears(car.MinLicenseYears) > rentDay)
            {
                return $"Bu araç için en az {car.MinLicenseYears} yıllık ehliyet gerekir.";
            }
            return null;
        }

        private RentalQuoteDto Calculate(Car car, RentalQuoteRequestDto request, out List<RentalExtra> rentalExtras)
        {
            // Başlayan her 24 saat bir gün sayılır.
            var days = (int)Math.Ceiling((request.ReturnDate - request.RentDate).TotalDays);
            var extras = _extraDal.GetAll();

            rentalExtras = request.Extras.Select(selection =>
            {
                var extra = extras.Single(e => e.Id == selection.ExtraId);
                return new RentalExtra
                {
                    Name = extra.Name,
                    Quantity = selection.Quantity,
                    TotalPrice = extra.Price * selection.Quantity * (extra.IsPerDay ? days : 1)
                };
            }).ToList();

            var quote = new RentalQuoteDto
            {
                Days = days,
                CarTotal = days * car.DailyPrice,
                ExtrasTotal = rentalExtras.Sum(e => e.TotalPrice),
                OneWayFee = request.PickupOfficeId == request.ReturnOfficeId ? 0 : _oneWayFee,
                Deposit = car.Deposit
            };
            quote.Total = quote.CarTotal + quote.ExtrasTotal + quote.OneWayFee;
            return quote;
        }

        private Customer FindMyCustomer()
        {
            var userId = _currentUser.Id;
            return _customerDal.Get(c => c.UserId == userId);
        }

        private Customer FindOrAddMyCustomer(string companyName)
        {
            var customer = FindMyCustomer();
            if (customer != null) return customer;

            customer = new Customer
            {
                UserId = _currentUser.Id.Value,
                CompanyName = string.IsNullOrWhiteSpace(companyName) ? null : companyName.Trim()
            };
            _customerDal.Add(customer);
            return customer;
        }

        // Telefonda okunurken karışan harf ve rakamlar (0/O, 1/I) kullanılmaz.
        private static string CreateCode() => "RC" + RandomNumberGenerator.GetString("ABCDEFGHJKLMNPRSTUVYZ23456789", 8);
    }
}
