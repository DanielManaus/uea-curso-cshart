using LivrariaOnline.Application.DTOs.Auth;
using LivrariaOnline.Application.Interfaces.Auth;
using LivrariaOnline.Application.Security;
using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Auth;

public class RegisterUserService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : IRegisterUser
{
    public async Task<AuthResponse> Execute(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new AppValidationException("Nome, email e senha sao obrigatorios.");
        }

        if (request.Password.Length < 6)
        {
            throw new AppValidationException("A senha precisa ter pelo menos 6 caracteres.");
        }

        if (await userRepository.EmailExistsAsync(request.Email))
        {
            throw new ConflictException("Ja existe usuario cadastrado com esse email.");
        }

        var user = new User(request.Name.Trim(), request.Email.Trim().ToLowerInvariant(), passwordHasher.Hash(request.Password));

        await userRepository.AddAsync(user);
        await unitOfWork.CommitAsync();

        return tokenService.Generate(user);
    }
}
