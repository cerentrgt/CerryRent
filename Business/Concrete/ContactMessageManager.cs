using System;
using System.Collections.Generic;
using System.Linq;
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
    public class ContactMessageManager : IContactMessageService
    {
        private readonly IContactMessageDal _contactMessageDal;

        public ContactMessageManager(IContactMessageDal contactMessageDal)
        {
            _contactMessageDal = contactMessageDal;
        }

        [SecuredOperation("contactmessage.list,admin")]
        public IDataResult<List<ContactMessage>> GetAll()
        {
            var messages = _contactMessageDal.GetAll().OrderByDescending(m => m.CreatedAt).ToList();
            return new SuccessDataResult<List<ContactMessage>>(messages);
        }

        [ValidationAspect(typeof(ContactMessageValidator))]
        public IResult Add(ContactMessage message)
        {
            message.Id = 0;
            message.CreatedAt = DateTime.Now;
            _contactMessageDal.Add(message);
            return new SuccessResult(Messages.ContactMessageAdded);
        }

        [SecuredOperation("contactmessage.delete,admin")]
        public IResult Delete(ContactMessage message)
        {
            _contactMessageDal.Delete(message);
            return new SuccessResult(Messages.ContactMessageDeleted);
        }
    }
}
