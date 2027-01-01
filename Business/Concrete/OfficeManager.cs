using System.Collections.Generic;
using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;

namespace Business.Concrete
{
    public class OfficeManager : IOfficeService
    {
        private readonly IOfficeDal _officeDal;

        public OfficeManager(IOfficeDal officeDal)
        {
            _officeDal = officeDal;
        }

        public IDataResult<List<Office>> GetAll()
        {
            return new SuccessDataResult<List<Office>>(_officeDal.GetAll());
        }

        [SecuredOperation("office.add,admin", Priority = 1)]
        [ValidationAspect(typeof(OfficeValidator), Priority = 2)]
        public IResult Add(Office office)
        {
            office.Id = 0;
            _officeDal.Add(office);
            return new SuccessResult(Messages.OfficeAdded);
        }

        [SecuredOperation("office.update,admin", Priority = 1)]
        [ValidationAspect(typeof(OfficeValidator), Priority = 2)]
        public IResult Update(Office office)
        {
            _officeDal.Update(office);
            return new SuccessResult(Messages.OfficeUpdated);
        }

        [SecuredOperation("office.delete,admin")]
        public IResult Delete(Office office)
        {
            _officeDal.Delete(office);
            return new SuccessResult(Messages.OfficeDeleted);
        }
    }
}
