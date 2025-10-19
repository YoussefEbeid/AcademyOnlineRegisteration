using Microsoft.AspNetCore.Mvc;
using Online_Registeration.Services;
using Online_Registeration.Shared.Models;

namespace Online_Registeration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courses;

        public CoursesController(ICourseService courses)
        {
            _courses = courses;
        }

        [HttpGet]
        public async Task<ActionResult<List<Course>>> GetAll()
        {
            var data = await _courses.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{courseId}/sections")]
        public async Task<ActionResult<List<Section>>> GetSections(int courseId)
        {
            var data = await _courses.GetSectionsAsync(courseId);
            return Ok(data);
        }
    }
}

