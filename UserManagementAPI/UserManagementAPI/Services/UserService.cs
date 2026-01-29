using UserManagementAPI.Repositories.Interfaces;
using UserManagementAPI.Services.Interfaces;

namespace UserManagementAPI.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
        => await _repo.GetAllAsync();

    public async Task<User?> GetByIdAsync(int id)
        => await _repo.GetByIdAsync(id);

    public async Task<User> CreateAsync(User user)
    {
        if (string.IsNullOrWhiteSpace(user.FullName))
            throw new ArgumentException("Full name is required");

        if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains("@"))
            throw new ArgumentException("A valid email is required");

        return await _repo.AddAsync(user);
    }

    public async Task<User?> UpdateAsync(int id, User user)
    {
        if (id != user.Id)
            throw new ArgumentException("ID mismatch");

        if (string.IsNullOrWhiteSpace(user.FullName))
            throw new ArgumentException("Full name is required");

        if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains("@"))
            throw new ArgumentException("A valid email is required");

        return await _repo.UpdateAsync(user);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repo.DeleteAsync(id);
}
