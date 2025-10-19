using Microsoft.EntityFrameworkCore;
using Online_Registeration.Data;
using Online_Registeration.Shared.Models;
using Online_Registeration.Shared.DTOs;

namespace Online_Registeration.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly ApplicationDbContext _context;

        public RegistrationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetStudentByRegistrationNumberAsync(string registrationNumber)
        {
            return await _context.Students
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Section)
                .ThenInclude(sec => sec.Course)
                .FirstOrDefaultAsync(s => s.RegistrationNumber == registrationNumber);
        }

        public async Task<Student> CreateStudentAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .Include(c => c.Sections)
                .ToListAsync();
        }

        public async Task<List<Section>> GetSectionsByCourseIdAsync(int courseId)
        {
            return await _context.Sections
                .Where(s => s.CourseId == courseId)
                .ToListAsync();
        }

        public async Task<Enrollment> EnrollStudentAsync(int studentId, int sectionId)
        {
            var enrollment = new Enrollment
            {
                StudentId = studentId,
                SectionId = sectionId,
                EnrolledAtUtc = DateTime.UtcNow,
                Status = Shared.Enums.EnrollmentStatus.Active
            };

            _context.Enrollments.Add(enrollment);
            
            // Update section capacity
            var section = await _context.Sections.FindAsync(sectionId);
            if (section != null)
            {
                section.EnrolledCount++;
            }

            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<bool> DropEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await _context.Enrollments.FindAsync(enrollmentId);
            if (enrollment == null) return false;

            // Update section capacity
            var section = await _context.Sections.FindAsync(enrollment.SectionId);
            if (section != null)
            {
                section.EnrolledCount--;
            }

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Enrollment>> GetStudentEnrollmentsAsync(int studentId)
        {
            return await _context.Enrollments
                .Include(e => e.Section)
                .ThenInclude(s => s.Course)
                .Where(e => e.StudentId == studentId && e.Status == Shared.Enums.EnrollmentStatus.Active)
                .ToListAsync();
        }

        public async Task<bool> UpdateSectionCapacityAsync(int sectionId, int change)
        {
            var section = await _context.Sections.FindAsync(sectionId);
            if (section == null) return false;

            section.EnrolledCount += change;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Section>> GetAvailableSectionsAsync()
        {
            return await _context.Sections
                .Include(s => s.Course)
                .Where(s => s.EnrolledCount < s.Capacity)
                .ToListAsync();
        }

        public async Task<bool> CheckScheduleConflictAsync(int studentId, string day, string timeSlot)
        {
            var studentEnrollments = await _context.Enrollments
                .Include(e => e.Section)
                .Where(e => e.StudentId == studentId && e.Status == Shared.Enums.EnrollmentStatus.Active)
                .ToListAsync();

            return studentEnrollments.Any(e => 
                e.Section.Day == day && 
                e.Section.TimeSlot == timeSlot);
        }

        public async Task<bool> CheckCreditLimitAsync(int studentId, int additionalCredits)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return false;

            var currentCredits = await _context.Enrollments
                .Include(e => e.Section)
                .ThenInclude(s => s.Course)
                .Where(e => e.StudentId == studentId && e.Status == Shared.Enums.EnrollmentStatus.Active)
                .SumAsync(e => e.Section.Course.Credits);

            return (currentCredits + additionalCredits) <= student.MaxCredits;
        }
    }
}
