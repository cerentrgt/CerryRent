using System.Collections.Generic;
using System.Linq;
using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using Core.Utilities.Security;
using DataAccess.Abstract;
using Entities.DTOs;

namespace Business.Concrete
{
    public class UserManager : IUserService
    {
        private readonly IUserDal _userDal;
        private readonly ICurrentUser _currentUser;

        public UserManager(IUserDal userDal, ICurrentUser currentUser)
        {
            _userDal = userDal;
            _currentUser = currentUser;
        }

        [SecuredOperation("user.list,admin")]
        public IDataResult<List<UserDto>> GetAll()
        {
            var users = _userDal.GetAll().Select(ToDto).ToList();

            return new SuccessDataResult<List<UserDto>>(users, Messages.UserListed);
        }

        [SecuredOperation]
        public IDataResult<UserDto> GetMe()
        {
            var userId = _currentUser.Id;
            var user = _userDal.Get(u => u.Id == userId);
            if (user == null) return new ErrorDataResult<UserDto>(Messages.UserNotFound);
            return new SuccessDataResult<UserDto>(ToDto(user));
        }

        [SecuredOperation(Priority = 1)]
        [ValidationAspect(typeof(UserForUpdateValidator), Priority = 2)]
        public IResult Update(UserForUpdateDto userForUpdateDto)
        {
            if (userForUpdateDto.Id != _currentUser.Id && !_currentUser.IsInRole("admin"))
            {
                throw new AuthorizationException(Messages.AuthorizationDenied, isAuthenticated: true);
            }

            var user = _userDal.Get(u => u.Id == userForUpdateDto.Id);
            if (user == null) return new ErrorResult(Messages.UserNotFound);

            var sameEmail = _userDal.Get(u => u.Email == userForUpdateDto.Email);
            if (sameEmail != null && sameEmail.Id != user.Id) return new ErrorResult(Messages.UserAlreadyExists);

            user.FirstName = userForUpdateDto.FirstName;
            user.LastName = userForUpdateDto.LastName;
            user.Email = userForUpdateDto.Email;
            _userDal.Update(user);
            return new SuccessResult(Messages.UserUpdated);
        }

        [SecuredOperation("user.delete,admin")]
        public IResult Delete(int userId)
        {
            var user = _userDal.Get(u => u.Id == userId);
            if (user == null) return new ErrorResult(Messages.UserNotFound);

            _userDal.Delete(user);
            return new SuccessResult(Messages.UserDeleted);
        }

        public IDataResult<List<OperationClaim>> GetClaims(User user)
        {
            return new SuccessDataResult<List<OperationClaim>>(_userDal.GetClaims(user));
        }

        public IDataResult<User> GetByMail(string email)
        {
            return new SuccessDataResult<User>(_userDal.Get(u => u.Email == email));
        }

        public IDataResult<User> GetById(int userId)
        {
            return new SuccessDataResult<User>(_userDal.Get(u => u.Id == userId));
        }

        public IResult UpdatePassword(User user)
        {
            _userDal.Update(user);
            return new SuccessResult(Messages.PasswordChanged);
        }

        private static UserDto ToDto(User user) => new()
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Status = user.Status
        };

        public IResult Add(User user)
        {
            _userDal.Add(user);
            return new SuccessResult(Messages.UserAdded);
        }
    }
}
