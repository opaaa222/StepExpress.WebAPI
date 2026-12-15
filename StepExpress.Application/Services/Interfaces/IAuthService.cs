using StepExpress.Domain.Models.DTOs.AuthDTOs;

namespace StepExpress.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDTO loginDTO);
        Task<AuthResponseDto> RegisterAsync(RegisterDTO registerDTO);
    }
}