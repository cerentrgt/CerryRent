using System;

namespace Core.Utilities.Security
{
    public class AuthorizationException : Exception
    {
        // false ise kullanıcı hiç giriş yapmamıştır (401), true ise yetkisi yetmiyordur (403).
        public bool IsAuthenticated { get; }

        public AuthorizationException(string message, bool isAuthenticated) : base(message)
        {
            IsAuthenticated = isAuthenticated;
        }
    }
}
