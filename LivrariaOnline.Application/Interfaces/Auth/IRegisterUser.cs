using LivrariaOnline.Application.DTOs.Auth;

namespace LivrariaOnline.Application.Interfaces.Auth;

public interface IRegisterUser
{
    Task<AuthResponse> Execute(RegisterRequest request);
}
