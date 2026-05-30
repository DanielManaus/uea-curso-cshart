using LivrariaOnline.Application.DTOs.Auth;

namespace LivrariaOnline.Application.Interfaces.Auth;

public interface ILoginUser
{
    Task<AuthResponse> Execute(LoginRequest request);
}
