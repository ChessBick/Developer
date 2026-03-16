using Developer.Test.Api.Helper;
using Developer.Test.Api.Models;

namespace Developer.Test.Api.Services
{
    public interface IStudentService
    {
        Task<Student> CreateStudent(Student student);
        Task DeleteStudent(int id);
        Task<Student> GetStudentById(int id);
        Task<PagedList<Student>> GetStudents(int pageSize = 3, int pageNumber = 1);
        Task UpdateStudent(Student student);
    }
}