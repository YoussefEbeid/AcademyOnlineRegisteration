using Microsoft.AspNetCore.Mvc;
using Online_Registeration.Services;
using Online_Registeration.Shared.DTOs;

namespace Online_Registeration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IStudentService _students;

        public AuthController(IStudentService students)
        {
            _students = students;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginModel model)
        {
            var student = await _students.GetByRegistrationNumberAsync(model.RegistrationNumber);
            if (student == null || student.Pin != model.PIN)
            {
                return Ok(new AuthResponseDto { IsSuccess = false, Message = "Incorrect data. Please verify your registration number and password." });
            }

            // Demo token only
            return Ok(new AuthResponseDto { IsSuccess = true, Token = "DEMO_TOKEN" });
        }
    }
}

