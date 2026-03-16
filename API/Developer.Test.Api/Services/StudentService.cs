using Developer.Test.Api.Context;
using Developer.Test.Api.Helper;
using Developer.Test.Api.Models;
using static Developer.Test.Api.Services.StudentService;

namespace Developer.Test.Api.Services
{
    public class StudentService : IStudentService
    {
        private StudentDbContext _context;

        public StudentService(StudentDbContext studentDbContext)
        {
            _context = studentDbContext;
        }

        public async Task<PagedList<Student>> GetStudents(int pageSize = 3, int pageNumber = 1)
        {
            var query = _context.Students.AsQueryable();

            query = query.OrderBy(s => s.Name);
            return await PagedList<Student>.CreateAsync(query, pageNumber, pageSize);

        }

        public async Task<Student> GetStudentById(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> CreateStudent(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public Task UpdateStudent(Student student)
        {
            _context.Update(student);
            return _context.SaveChangesAsync();
        }

        public Task DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                return _context.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }

    }
}
