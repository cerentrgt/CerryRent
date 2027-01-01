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
    public class ExtraManager : IExtraService
    {
        private readonly IExtraDal _extraDal;

        public ExtraManager(IExtraDal extraDal)
        {
            _extraDal = extraDal;
        }

        public IDataResult<List<Extra>> GetAll()
        {
            return new SuccessDataResult<List<Extra>>(_extraDal.GetAll());
        }

        [SecuredOperation("extra.add,admin", Priority = 1)]
        [ValidationAspect(typeof(ExtraValidator), Priority = 2)]
        public IResult Add(Extra extra)
        {
            extra.Id = 0;
            _extraDal.Add(extra);
            return new SuccessResult(Messages.ExtraAdded);
        }

        [SecuredOperation("extra.update,admin", Priority = 1)]
        [ValidationAspect(typeof(ExtraValidator), Priority = 2)]
        public IResult Update(Extra extra)
        {
            _extraDal.Update(extra);
            return new SuccessResult(Messages.ExtraUpdated);
        }

        [SecuredOperation("extra.delete,admin")]
        public IResult Delete(Extra extra)
        {
            _extraDal.Delete(extra);
            return new SuccessResult(Messages.ExtraDeleted);
        }
    }
}
