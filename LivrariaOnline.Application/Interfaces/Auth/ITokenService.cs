using LivrariaOnline.Application.DTOs.Auth;
using LivrariaOnline.Domain.Entities;

namespace LivrariaOnline.Application.Interfaces.Auth;

public interface ITokenService
{
    AuthResponse Generate(User user);
}
