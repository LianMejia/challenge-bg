// Modules/Seguridad/Users/Domain/Repository/IUserRepository.cs
using ChallengeBG.Modules.Users.Domain.Entity;

namespace ChallengeBG.Modules.Users.Domain.Repository;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
}