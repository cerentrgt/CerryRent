using System;
using System.Linq;
using Business.Constants;
using Castle.DynamicProxy;
using Core.Utilities.Interceptors;
using Core.Utilities.IoC;
using Core.Utilities.Security;
using Microsoft.Extensions.DependencyInjection;

namespace Business.BusinessAspects.Autofac
{
    // Rol verilmezse sadece giriş yapılmış olması yeterlidir.
    public class SecuredOperation : MethodInterception
    {
        private readonly string[] _roles;

        public SecuredOperation(string roles = "")
        {
            _roles = roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }

        protected override void OnBefore(IInvocation invocation)
        {
            var currentUser = ServiceTool.ServiceProvider.GetRequiredService<ICurrentUser>();

            if (currentUser.Id == null)
            {
                throw new AuthorizationException(Messages.LoginRequired, isAuthenticated: false);
            }

            if (_roles.Length > 0 && !_roles.Any(currentUser.IsInRole))
            {
                throw new AuthorizationException(Messages.AuthorizationDenied, isAuthenticated: true);
            }
        }
    }
}
