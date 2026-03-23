using Shared.Database;
using Shared.Models;
using Shared.UnitOfWork;

namespace Shared.Repository;

public sealed class UserRepository: RepositoryBase, IUserRepository
{

    public UserRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public async Task<IEnumerable<User?>> GetUserByIdAsync(IEnumerable<int> ids)
    {
        const string sql = "select * from users where id = ANY(@ids)";
        return await QueryAsync<User>(sql);
    }


    public async Task<IEnumerable<User>?> GetUsersAsync()
    {
        const string sql = "select * from users order by Username";
        return await QueryAsync<User>(sql);
    }


    public async Task CreateUserAsync(IEnumerable<User> users)
    {
        const string sql = $"insert into users (Username, Email, created_at) values (@Name, @email, now())";

        await ExecuteAsync(sql, users);
    }


    public async Task<bool> UpdateUserAsync(IEnumerable<User> users)
    {
        const string sql = "update users set Username=@Username, Email=@Email, created_at=now() where id=@Id";
        var affraid = await  ExecuteAsync(sql, users);
        return affraid > 0;
    }


    public async Task<bool> DeleteUserByIdsAsync(IEnumerable<int> ids)
    {
        if (!ids.Any())
        {
            return false;
        }
        const string sql = "delete from users where id = ANY(@ids)";
        var affected = await ExecuteAsync(sql, ids);
        return affected > 0;
    }

}
