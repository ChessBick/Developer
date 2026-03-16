using Developer.Test.Web.Models;

namespace Developer.Test.Web.Services
{
    public interface IUserService
    {
        Task<bool> AddUser(User user);
        Task<bool> DeleteUser(Guid id);
        Task<IEnumerable<User>> GetAllUsers();
        Task<User> GetUserById(Guid id);
        Task<bool> UpdateUser(User user);
    }
}