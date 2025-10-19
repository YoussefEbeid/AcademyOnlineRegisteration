using Online_Registeration.Client.Services;
using Online_Registeration.Shared.DTOs;

namespace Online_Registeration.Client.Services
{
    // Mock DTO for completeness
    //public class AuthResponseDto { public bool IsSuccess { get; set; } public string Token { get; set; } public string Message { get; set; } }

    public interface IClientAuthenticationService
    {
        Task<AuthResponseDto> LoginAsync(string regNo, string pin);
    }
}
