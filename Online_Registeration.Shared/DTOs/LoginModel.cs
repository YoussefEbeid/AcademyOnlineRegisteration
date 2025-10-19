using System.ComponentModel.DataAnnotations;

namespace Online_Registeration.Shared.DTOs
{
    public class LoginModel
    {
        [Required]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required]
        public string PIN { get; set; } = string.Empty;
    }
}
