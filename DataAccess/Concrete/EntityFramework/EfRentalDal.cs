using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfRentalDal : EfEntityRepositoryBase<Rental, OtoKiralamaContext>, IRentalDal
    {
        public EfRentalDal(IDbContextFactory<OtoKiralamaContext> contextFactory) : base(contextFactory)
        {
        }

        // İade tarihi boş olan kiralama açık uçludur: araç geri gelene kadar doludur.
        internal static IQueryable<Rental> Overlapping(IQueryable<Rental> rentals, DateTime rentDate, DateTime returnDate) =>
            rentals.Where(r =>
                r.Status != RentalStatus.Cancelled
                && (r.ReturnDate == null || r.ReturnDate > rentDate)
                && r.RentDate < returnDate);

        public List<RentalDetailDto> GetRentalDetails(Expression<Func<Rental, bool>> filter = null)
        {
            using var context = ContextFactory.CreateDbContext();
            var rentals = filter == null ? context.Rentals : context.Rentals.Where(filter);
            var result = from r in rentals
                         join c in context.Cars on r.CarId equals c.Id
                         join b in context.Brands on c.BrandId equals b.BrandId
                         join cu in context.Customers on r.CustomerId equals cu.Id
                         join u in context.Users on cu.UserId equals u.Id
                         orderby r.RentDate descending
                         select new RentalDetailDto
                         {
                             Id = r.Id,
                             Code = r.Code,
                             Status = r.Status,
                             CarId = r.CarId,
                             BrandName = b.BrandName,
                             ModelName = c.ModelName,
                             FirstName = u.FirstName,
                             LastName = u.LastName,
                             Email = u.Email,
                             CompanyName = cu.CompanyName,
                             DriverName = r.DriverName,
                             DriverPhone = r.DriverPhone,
                             PickupOffice = context.Offices.Where(o => o.Id == r.PickupOfficeId).Select(o => o.Name).FirstOrDefault(),
                             ReturnOffice = context.Offices.Where(o => o.Id == r.ReturnOfficeId).Select(o => o.Name).FirstOrDefault(),
                             RentDate = r.RentDate,
                             ReturnDate = r.ReturnDate,
                             CreatedAt = r.CreatedAt,
                             TotalPrice = r.TotalPrice,
                             Extras = context.RentalExtras.Where(e => e.RentalId == r.Id)
                                 .Select(e => new RentalExtraDto { Name = e.Name, Quantity = e.Quantity, TotalPrice = e.TotalPrice })
                                 .ToList()
                         };

            return result.ToList();
        }

        public bool IsCarAvailable(int carId, DateTime rentDate, DateTime returnDate)
        {
            using var context = ContextFactory.CreateDbContext();
            return !Overlapping(context.Rentals, rentDate, returnDate).Any(r => r.CarId == carId);
        }

        public bool TryReserve(Rental rental, List<RentalExtra> extras)
        {
            using var context = ContextFactory.CreateDbContext();
            // Kontrol ile kayıt arasına başka bir kiralama girememesi için ikisi aynı transaction'da.
            using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);

            if (Overlapping(context.Rentals, rental.RentDate, rental.ReturnDate.Value).Any(r => r.CarId == rental.CarId))
            {
                return false;
            }

            context.Rentals.Add(rental);
            context.SaveChanges();

            extras.ForEach(e => e.RentalId = rental.Id);
            context.RentalExtras.AddRange(extras);
            context.SaveChanges();

            transaction.Commit();
            return true;
        }
    }
}
