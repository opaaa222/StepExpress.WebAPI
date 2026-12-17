using StepExpress.Domain.Models.Entities;

namespace StepExpress.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<ICollection<User>> GetAllUsersAsync();
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByDriverIdAsync(int driverId);
        Task CreateUserAsync(User user);
        void DeleteUser(User user);
    }
}