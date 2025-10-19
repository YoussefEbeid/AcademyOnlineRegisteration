using Microsoft.AspNetCore.Mvc;
using Online_Registeration.Services;
using Online_Registeration.Shared.Models;
using Online_Registeration.Shared.DTOs;

namespace Online_Registeration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpGet("student/{registrationNumber}")]
        public async Task<ActionResult<Student>> GetStudent(string registrationNumber)
        {
            var student = await _registrationService.GetStudentByRegistrationNumberAsync(registrationNumber);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        [HttpPost("student")]
        public async Task<ActionResult<Student>> CreateStudent([FromBody] Student student)
        {
            var createdStudent = await _registrationService.CreateStudentAsync(student);
            return CreatedAtAction(nameof(GetStudent), new { registrationNumber = student.RegistrationNumber }, createdStudent);
        }

        [HttpGet("courses")]
        public async Task<ActionResult<List<Course>>> GetCourses()
        {
            var courses = await _registrationService.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpGet("courses/{courseId}/sections")]
        public async Task<ActionResult<List<Section>>> GetCourseSections(int courseId)
        {
            var sections = await _registrationService.GetSectionsByCourseIdAsync(courseId);
            return Ok(sections);
        }

        [HttpPost("enroll")]
        public async Task<ActionResult<Enrollment>> EnrollStudent([FromBody] EnrollmentRequest request)
        {
            // Check if student exists
            var student = await _registrationService.GetStudentByRegistrationNumberAsync(request.RegistrationNumber);
            if (student == null)
                return NotFound("Student not found");

            // Check schedule conflict
            var hasConflict = await _registrationService.CheckScheduleConflictAsync(student.Id, request.Day, request.TimeSlot);
            if (hasConflict)
                return BadRequest("Schedule conflict detected");

            // Check credit limit
            var course = await _registrationService.GetAllCoursesAsync();
            var selectedCourse = course.FirstOrDefault(c => c.Id == request.CourseId);
            if (selectedCourse == null)
                return NotFound("Course not found");

            var withinCreditLimit = await _registrationService.CheckCreditLimitAsync(student.Id, selectedCourse.Credits);
            if (!withinCreditLimit)
                return BadRequest("Credit limit exceeded");

            var enrollment = await _registrationService.EnrollStudentAsync(student.Id, request.SectionId);
            return Ok(enrollment);
        }

        [HttpDelete("enrollments/{enrollmentId}")]
        public async Task<ActionResult> DropEnrollment(int enrollmentId)
        {
            var success = await _registrationService.DropEnrollmentAsync(enrollmentId);
            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpGet("students/{studentId}/enrollments")]
        public async Task<ActionResult<List<Enrollment>>> GetStudentEnrollments(int studentId)
        {
            var enrollments = await _registrationService.GetStudentEnrollmentsAsync(studentId);
            return Ok(enrollments);
        }

        [HttpGet("sections/available")]
        public async Task<ActionResult<List<Section>>> GetAvailableSections()
        {
            var sections = await _registrationService.GetAvailableSectionsAsync();
            return Ok(sections);
        }
    }

    public class EnrollmentRequest
    {
        public string RegistrationNumber { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public int SectionId { get; set; }
        public string Day { get; set; } = string.Empty;
        public string TimeSlot { get; set; } = string.Empty;
    }
}
