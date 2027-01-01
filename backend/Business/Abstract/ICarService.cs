using Core.Utilities.Results;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICarService
    {
        IDataResult<List<Car>> GetAll();
        IDataResult<Car> GetById(int carId);
        IDataResult<List<Car>> GetByDailyPrice(decimal min,decimal max);
        IDataResult<List<Car>> GetCarsByColorId(int colorId);
        IDataResult<List<Car>> GetCarsByBrandId(int brandId);
        IDataResult<List<CarDetailDto>> GetCarDetailById(int id);
        IDataResult<List<CarDetailDto>> GetCarDetail();
        IDataResult<List<CarDetailDto>> GetAvailable(DateTime rentDate, DateTime returnDate);
        IDataResult<List<CarDetailDto>> GetCarDetailByBrand(int brandId);
        IDataResult<List<CarDetailDto>> GetCarDetailByColor(int colorId);
        IDataResult<List<CarDetailDto>> GetCarsDetailByBrandIdAndColorId(int brandId, int colorId);
        // Yeni aracın numarasını döndürür.
        IDataResult<int> Add(Car car);
        IResult Delete(Car car);
        IResult Update(Car car);
        

    }
}
