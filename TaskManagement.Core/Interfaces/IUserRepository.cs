using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface IUserRepository
{
    Task<User> GetByUsernameAsync(string username);

    Task<User> GetByIdAsync(int id);

    Task AddAsync(User user);
}