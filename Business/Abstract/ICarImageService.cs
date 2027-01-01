using Core.Utilities.Results;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICarImageService
    {
        IDataResult<List<CarImage>> GetAll();
        IDataResult<CarImage> GetById(int carImageId);
        IDataResult<List<CarImage>> GetByCarId(int carId); 
        IResult Add(CarImagesDto carImage);
        IResult Update(CarImagesDto carImage);
        IResult Delete(int carImageId);
        IResult DeleteByCarId(int carId);
    }
}
