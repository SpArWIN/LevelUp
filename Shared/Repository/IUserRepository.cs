using Shared.Models;

namespace Shared.Repository;

public interface IUserRepository
{
    Task<IEnumerable<User?>> GetUserByIdAsync(IEnumerable<int> ids);

    Task<IEnumerable<User>?> GetUsersAsync();

    Task CreateUserAsync(IEnumerable<User> users);

    Task<bool> UpdateUserAsync(IEnumerable<User> users);

    Task<bool> DeleteUserByIdsAsync(IEnumerable<int> ids);
}
