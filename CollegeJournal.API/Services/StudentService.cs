using CollegeJournal.API.Models;
using CollegeJournal.API.Data;
using Microsoft.EntityFrameworkCore;

namespace CollegeJournal.API.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetStudentsAsync();
        Task<Student?> GetStudentAsync(Guid id);
        Task<List<Student>> GetStudentsByGroupAsync(string group);
        Task<Student> CreateStudentAsync(Student student);
    }

    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetStudentsAsync()
        {
            return await _context.Students
                .Include(s => s.Grades)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentAsync(Guid id)
        {
            return await _context.Students
                .Include(s => s.Grades)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Student>> GetStudentsByGroupAsync(string group)
        {
            return await _context.Students
                .Where(s => s.Group == group)
                .Include(s => s.Grades)
                .ToListAsync();
        }

        public async Task<Student> CreateStudentAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }
    }
}