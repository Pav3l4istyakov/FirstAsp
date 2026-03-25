using FirstAsp.Domain;

namespace FirstAsp.Service
{
    public interface IAuthService
    {
        Task<string?> Authenticate(LoginRequest request);
        Task<bool> Register(LoginRequest request);
    }

    public class AuthService : IAuthService
    {
        public async Task<string?> Authenticate(LoginRequest request)
        {
            return "";
        }

        public async Task<bool> Register(LoginRequest request)
        {
            return true;
        }
    }
}

