using System.Collections.Generic;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using Entities.DTOs;

namespace Business.Abstract
{
    public interface IUserService
    {
        IDataResult<List<UserDto>> GetAll();
        IDataResult<UserDto> GetMe();
        IResult Update(UserForUpdateDto user);
        IResult Delete(int userId);

        // Aşağıdakiler parola verisi içerir ve giriş/kayıt sırasında kullanılır; controller'dan çağrılmamalıdır.
        IDataResult<List<OperationClaim>> GetClaims(User user);
        IDataResult<User> GetByMail(string email);
        IDataResult<User> GetById(int userId);
        IResult UpdatePassword(User user);
        IResult Add(User user);
    }
}
