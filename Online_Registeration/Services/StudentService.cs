using Microsoft.EntityFrameworkCore;
using Online_Registeration.Data;
using Online_Registeration.Shared.DTOs;
using Online_Registeration.Shared.Models;

namespace Online_Registeration.Services
{
    public interface IStudentService
    {
        Task<Student?> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken ct = default);
        Task<StudentProfileDto?> GetProfileAsync(int studentId, CancellationToken ct = default);
    }

    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _db;

        public StudentService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Student?> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken ct = default)
        {
            return await _db.Students.FirstOrDefaultAsync(s => s.RegistrationNumber == registrationNumber, ct);
        }

        public async Task<StudentProfileDto?> GetProfileAsync(int studentId, CancellationToken ct = default)
        {
            var s = await _db.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == studentId, ct);
            if (s == null) return null;
            return new StudentProfileDto
            {
                Id = s.Id,
                RegistrationNumber = s.RegistrationNumber,
                FullName = s.FullName,
                CurrentCredits = s.CurrentCredits
            };
        }
    }
}

