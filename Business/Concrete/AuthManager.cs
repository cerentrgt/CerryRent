using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using Core.Utilities.Security;
using Core.Utilities.Security.Hashing;
using Core.Utilities.Security.JWT;
using Entities.DTOs;

namespace Business.Concrete
{
    public class AuthManager : IAuthService
    {
        private readonly IUserService _userService;
        private readonly ITokenHelper _tokenHelper;
        private readonly ICurrentUser _currentUser;

        public AuthManager(IUserService userService, ITokenHelper tokenHelper, ICurrentUser currentUser)
        {
            _userService = userService;
            _tokenHelper = tokenHelper;
            _currentUser = currentUser;
        }

        [ValidationAspect(typeof(UserForRegisterValidator))]
        public IDataResult<User> Register(UserForRegisterDto userForRegisterDto)
        {
            if (_userService.GetByMail(userForRegisterDto.Email).Data != null)
            {
                return new ErrorDataResult<User>(Messages.UserAlreadyExists);
            }

            HashingHelper.CreatePasswordHash(userForRegisterDto.Password, out var passwordHash, out var passwordSalt);
            var user = new User
            {
                Email = userForRegisterDto.Email,
                FirstName = userForRegisterDto.FirstName,
                LastName = userForRegisterDto.LastName,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Status = true
            };
            _userService.Add(user);
            return new SuccessDataResult<User>(user, Messages.UserRegistered);
        }

        public IDataResult<User> Login(UserForLoginDto userForLoginDto)
        {
            var user = _userService.GetByMail(userForLoginDto.Email).Data;
            if (user == null)
            {
                return new ErrorDataResult<User>(Messages.UserNotFound);
            }

            if (!HashingHelper.VerifyPasswordHash(userForLoginDto.Password, user.PasswordHash, user.PasswordSalt))
            {
                return new ErrorDataResult<User>(Messages.PasswordError);
            }

            if (!user.Status)
            {
                return new ErrorDataResult<User>(Messages.UserInactive);
            }

            return new SuccessDataResult<User>(user, Messages.SuccessfulLogin);
        }

        [SecuredOperation(Priority = 1)]
        [ValidationAspect(typeof(PasswordChangeValidator), Priority = 2)]
        public IResult ChangePassword(PasswordChangeDto passwordChangeDto)
        {
            var user = _userService.GetById(_currentUser.Id.Value).Data;
            if (user == null) return new ErrorResult(Messages.UserNotFound);
            if (!HashingHelper.VerifyPasswordHash(passwordChangeDto.OldPassword, user.PasswordHash, user.PasswordSalt))
            {
                return new ErrorResult(Messages.PasswordError);
            }

            HashingHelper.CreatePasswordHash(passwordChangeDto.NewPassword, out var passwordHash, out var passwordSalt);
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            return _userService.UpdatePassword(user);
        }

        public IDataResult<AccessToken> CreateAccessToken(User user)
        {
            var claims = _userService.GetClaims(user);
            var accessToken = _tokenHelper.CreateToken(user, claims.Data);
            return new SuccessDataResult<AccessToken>(accessToken, Messages.AccessTokenCreated);
        }
    }
}
