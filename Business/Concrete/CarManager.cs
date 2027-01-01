using System;
using System.Collections.Generic;
using System.Linq;
using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Caching;
using Core.Aspects.Autofac.Performance;
using Core.Aspects.Autofac.Validation;
using Core.Utilities.FileOperations;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;

namespace Business.Concrete
{
    public class CarManager : ICarService
    {
        private readonly ICarDal _carDal;
        private readonly ICarImageDal _carImageDal;
        private readonly IImageStorage _imageStorage;

        public CarManager(ICarDal carDal, ICarImageDal carImageDal, IImageStorage imageStorage)
        {
            _carDal = carDal;
            _carImageDal = carImageDal;
            _imageStorage = imageStorage;
        }

        [SecuredOperation("car.add,admin", Priority = 1)]
        [ValidationAspect(typeof(CarValidator), Priority = 2)]
        [CacheRemoveAspect("ICarService.Get", Priority = 3)]
        public IDataResult<int> Add(Car car)
        {
            car.Id = 0;
            _carDal.Add(car);
            return new SuccessDataResult<int>(car.Id, Messages.CarAdded);
        }

        [SecuredOperation("car.update,admin", Priority = 1)]
        [ValidationAspect(typeof(CarValidator), Priority = 2)]
        [CacheRemoveAspect("ICarService.Get", Priority = 3)]
        public IResult Update(Car car)
        {
            _carDal.Update(car);
            return new SuccessResult(Messages.CarUpdated);
        }

        [SecuredOperation("car.delete,admin", Priority = 1)]
        [CacheRemoveAspect("ICarService.Get", Priority = 2)]
        public IResult Delete(Car car)
        {
            // Resim kayıtları araçla birlikte veritabanından silinir, dosyaları ayrıca temizlemek gerekir.
            var imagePaths = _carImageDal.GetAll(i => i.CarId == car.Id).Select(i => i.ImagePath).ToList();
            _carDal.Delete(car);
            imagePaths.ForEach(_imageStorage.Delete);
            return new SuccessResult(Messages.CarDeleted);
        }

        [PerformanceAspect(10)]
        public IDataResult<List<Car>> GetAll()
        {
            return new SuccessDataResult<List<Car>>(_carDal.GetAll(), Messages.CarListed);
        }

        public IDataResult<Car> GetById(int carId)
        {
            return new SuccessDataResult<Car>(_carDal.Get(c => c.Id == carId));
        }

        public IDataResult<List<Car>> GetByDailyPrice(decimal min, decimal max)
        {
            return new SuccessDataResult<List<Car>>(_carDal.GetAll(c => c.DailyPrice >= min && c.DailyPrice <= max));
        }

        [CacheAspect]
        public IDataResult<List<Car>> GetCarsByColorId(int colorId)
        {
            return new SuccessDataResult<List<Car>>(_carDal.GetCarsByColorId(colorId));
        }

        [CacheAspect]
        public IDataResult<List<Car>> GetCarsByBrandId(int brandId)
        {
            return new SuccessDataResult<List<Car>>(_carDal.GetCarsByBrandId(brandId));
        }

        public IDataResult<List<CarDetailDto>> GetCarDetail()
        {
            return new SuccessDataResult<List<CarDetailDto>>(_carDal.GetCarDetials());
        }

        public IDataResult<List<CarDetailDto>> GetAvailable(DateTime rentDate, DateTime returnDate)
        {
            if (returnDate <= rentDate) return new ErrorDataResult<List<CarDetailDto>>(Messages.DatesInvalid);
            return new SuccessDataResult<List<CarDetailDto>>(_carDal.GetAvailableCarDetails(rentDate, returnDate));
        }

        public IDataResult<List<CarDetailDto>> GetCarDetailById(int id)
        {
            return new SuccessDataResult<List<CarDetailDto>>(_carDal.GetCarDetials(c => c.Id == id));
        }

        public IDataResult<List<CarDetailDto>> GetCarDetailByBrand(int brandId)
        {
            return new SuccessDataResult<List<CarDetailDto>>(_carDal.GetCarDetials(c => c.BrandId == brandId));
        }

        public IDataResult<List<CarDetailDto>> GetCarDetailByColor(int colorId)
        {
            return new SuccessDataResult<List<CarDetailDto>>(_carDal.GetCarDetials(c => c.ColorId == colorId));
        }

        public IDataResult<List<CarDetailDto>> GetCarsDetailByBrandIdAndColorId(int brandId, int colorId)
        {
            return new SuccessDataResult<List<CarDetailDto>>(
                _carDal.GetCarDetials(c => c.BrandId == brandId && c.ColorId == colorId),
                Messages.GetSuccessCarMessage);
        }
    }
}
