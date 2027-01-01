using System.Collections.Generic;
using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface IExtraService
    {
        IDataResult<List<Extra>> GetAll();
        IResult Add(Extra extra);
        IResult Update(Extra extra);
        IResult Delete(Extra extra);
    }
}
