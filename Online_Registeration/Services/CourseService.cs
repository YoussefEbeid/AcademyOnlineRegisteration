using Microsoft.EntityFrameworkCore;
using Online_Registeration.Data;
using Online_Registeration.Shared.Models;

namespace Online_Registeration.Services
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllAsync(CancellationToken ct = default);
        Task<List<Section>> GetSectionsAsync(int courseId, CancellationToken ct = default);
    }

    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _db;

        public CourseService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Course>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Courses.AsNoTracking().ToListAsync(ct);
        }

        public async Task<List<Section>> GetSectionsAsync(int courseId, CancellationToken ct = default)
        {
            return await _db.Sections.AsNoTracking().Where(s => s.CourseId == courseId).ToListAsync(ct);
        }
    }
}

