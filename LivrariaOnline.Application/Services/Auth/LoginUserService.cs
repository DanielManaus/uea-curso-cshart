using LivrariaOnline.Application.DTOs.Auth;
using LivrariaOnline.Application.Interfaces.Auth;
using LivrariaOnline.Application.Security;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Auth;

public class LoginUserService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : ILoginUser
{
    public async Task<AuthResponse> Execute(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new AppValidationException("Email e senha sao obrigatorios.");
        }

        var user = await userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAppException("Email ou senha invalidos.");
        }

        return tokenService.Generate(user);
    }
}
