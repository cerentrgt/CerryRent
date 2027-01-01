using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Core.DataAccess;
using Entities.Concrete;
using Entities.DTOs;

namespace DataAccess.Abstract
{
    public interface ICarDal : IEntityRepository<Car>
    {
        List<Car> GetCarsByBrandId(int brandId);
        List<Car> GetCarsByColorId(int colorId);
        List<CarDetailDto> GetCarDetials(Expression<Func<CarDetailDto, bool>> filter = null);
        List<CarDetailDto> GetAvailableCarDetails(DateTime rentDate, DateTime returnDate);
    }
}
