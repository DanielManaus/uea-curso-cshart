using LivrariaOnline.Application.DTOs.Auth;
using LivrariaOnline.Application.Interfaces.Auth;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Auth;

public class GetCurrentUserService(IUserRepository userRepository) : IGetCurrentUser
{
    public async Task<MeResponse> Execute(int userId)
    {
        var user = await userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException("Usuario autenticado nao encontrado.");

        return ResponseMapper.ToMeResponse(user);
    }
}
