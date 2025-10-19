using Microsoft.AspNetCore.Mvc;
using Online_Registeration.Services;
using Online_Registeration.Shared.DTOs;

namespace Online_Registeration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollment;

        public EnrollmentController(IEnrollmentService enrollment)
        {
            _enrollment = enrollment;
        }

        [HttpPost("register")]
        public async Task<ActionResult<EnrollmentResultDto>> Register([FromBody] RegistrationRequestDto request)
        {
            var result = await _enrollment.RegisterAsync(request);
            return Ok(result);
        }
    }
}

