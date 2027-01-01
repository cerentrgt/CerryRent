using System.Collections.Generic;
using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface IContactMessageService
    {
        IDataResult<List<ContactMessage>> GetAll();
        IResult Add(ContactMessage message);
        IResult Delete(ContactMessage message);
    }
}
