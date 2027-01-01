using System.Collections.Generic;
using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface IOfficeService
    {
        IDataResult<List<Office>> GetAll();
        IResult Add(Office office);
        IResult Update(Office office);
        IResult Delete(Office office);
    }
}
