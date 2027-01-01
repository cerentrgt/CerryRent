using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfCarDal : EfEntityRepositoryBase<Car, OtoKiralamaContext>, ICarDal
    {
        public EfCarDal(IDbContextFactory<OtoKiralamaContext> contextFactory) : base(contextFactory)
        {
        }

        public List<CarDetailDto> GetCarDetials(Expression<Func<CarDetailDto, bool>> filter = null)
        {
            using var context = ContextFactory.CreateDbContext();
            var result = Details(context, context.Cars);
            return filter == null ? result.ToList() : result.Where(filter).ToList();
        }

        public List<CarDetailDto> GetAvailableCarDetails(DateTime rentDate, DateTime returnDate)
        {
            using var context = ContextFactory.CreateDbContext();
            var busyCarIds = EfRentalDal.Overlapping(context.Rentals, rentDate, returnDate).Select(r => r.CarId);
            return Details(context, context.Cars.Where(c => !busyCarIds.Contains(c.Id))).ToList();
        }

        public List<Car> GetCarsByBrandId(int brandId) => GetAll(c => c.BrandId == brandId);

        public List<Car> GetCarsByColorId(int colorId) => GetAll(c => c.ColorId == colorId);

        private static IQueryable<CarDetailDto> Details(OtoKiralamaContext context, IQueryable<Car> cars) =>
            from c in cars
            join b in context.Brands on c.BrandId equals b.BrandId
            join p in context.Colors on c.ColorId equals p.ColorId
            orderby c.Id
            select new CarDetailDto
            {
                Id = c.Id,
                BrandId = c.BrandId,
                BrandName = b.BrandName,
                ModelName = c.ModelName,
                ColorId = c.ColorId,
                ColorName = p.ColorName,
                ModelYears = c.ModelYears,
                DailyPrice = c.DailyPrice,
                Descriptions = c.Descriptions,
                Segment = c.Segment,
                Transmission = c.Transmission,
                FuelType = c.FuelType,
                Seats = c.Seats,
                Luggage = c.Luggage,
                Deposit = c.Deposit,
                DailyKmLimit = c.DailyKmLimit,
                MinDriverAge = c.MinDriverAge,
                MinLicenseYears = c.MinLicenseYears,
                ImagePath = context.CarImages.Where(i => i.CarId == c.Id).OrderBy(i => i.Id).Select(i => i.ImagePath).FirstOrDefault()
            };
    }
}
