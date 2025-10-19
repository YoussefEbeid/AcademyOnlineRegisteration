using Microsoft.EntityFrameworkCore;
using Online_Registeration.Data;
using Online_Registeration.Shared.DTOs;
using Online_Registeration.Shared.Enums;
using Online_Registeration.Shared.Models;

namespace Online_Registeration.Services
{
    public class EnrollmentResultDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public int NewCredits { get; set; }
    }

    public interface IEnrollmentService
    {
        Task<EnrollmentResultDto> RegisterAsync(RegistrationRequestDto request, CancellationToken ct = default);
    }

    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _db;

        public EnrollmentService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<EnrollmentResultDto> RegisterAsync(RegistrationRequestDto request, CancellationToken ct = default)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == request.StudentId, ct);
            var section = await _db.Sections.Include(s => s.Course).FirstOrDefaultAsync(s => s.Id == request.SectionId, ct);
            if (student == null || section == null)
            {
                return new EnrollmentResultDto { IsSuccess = false, Message = "Invalid student or section." };
            }

            var existing = await _db.Enrollments.AnyAsync(e => e.StudentId == student.Id && e.SectionId == section.Id && e.Status == EnrollmentStatus.Active, ct);
            if (existing)
            {
                return new EnrollmentResultDto { IsSuccess = false, Message = "Already enrolled in this section.", NewCredits = student.CurrentCredits };
            }

            var activeCount = await _db.Enrollments.CountAsync(e => e.StudentId == student.Id && e.Status == EnrollmentStatus.Active, ct);
            if (activeCount >= section.Capacity)
            {
                return new EnrollmentResultDto { IsSuccess = false, Message = "Section is full.", NewCredits = student.CurrentCredits };
            }

            var enrollment = new Enrollment
            {
                StudentId = student.Id,
                SectionId = section.Id,
                Status = EnrollmentStatus.Active
            };

            _db.Enrollments.Add(enrollment);
            student.CurrentCredits += section.Course?.Credits ?? 0;
            await _db.SaveChangesAsync(ct);

            return new EnrollmentResultDto { IsSuccess = true, Message = "Enrolled successfully.", NewCredits = student.CurrentCredits };
        }
    }
}

