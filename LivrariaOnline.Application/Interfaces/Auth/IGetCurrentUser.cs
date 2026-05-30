using LivrariaOnline.Application.DTOs.Auth;

namespace LivrariaOnline.Application.Interfaces.Auth;

public interface IGetCurrentUser
{
    Task<MeResponse> Execute(int userId);
}
