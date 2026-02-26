using YoutubersChai.Api.Application.Dtos;

namespace YoutubersChai.Api.Domain.Interfaces.IApplication
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
        Task<RegisterResponseDto> RegisterAsync(UserRegisterRequestDto request, string? roleOverride = null);
    }
}
