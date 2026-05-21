using System.Collections.Concurrent;
using UserManagementApi.Models;

namespace UserManagementApi.Services;

public class InMemoryUserService : IUserService
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _nextId;

    public InMemoryUserService()
    {
        Create(new User { FirstName = "Ada", LastName = "Lovelace", Email = "ada@example.com", Department = "Engineering" });
        Create(new User { FirstName = "Alan", LastName = "Turing", Email = "alan@example.com", Department = "Research" });
    }

    public IEnumerable<User> GetAll() => _users.Values.OrderBy(u => u.Id);

    public User? GetById(int id) => _users.TryGetValue(id, out var user) ? user : null;

    public User Create(User user)
    {
        user.Id = Interlocked.Increment(ref _nextId);
        _users[user.Id] = user;
        return user;
    }

    public bool Update(int id, User user)
    {
        if (!_users.ContainsKey(id)) return false;
        user.Id = id;
        _users[id] = user;
        return true;
    }

    public bool Delete(int id) => _users.TryRemove(id, out _);
}
