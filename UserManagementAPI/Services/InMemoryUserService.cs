using System.Collections.Concurrent;
using UserManagementAPI.Contracts;

namespace UserManagementAPI.Services;

public sealed class InMemoryUserService : IUserService
{
    private readonly ConcurrentDictionary<int, UserResponse> _users = new();
    private int _nextId;

    public IReadOnlyList<UserResponse> GetAll(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.Values.OrderBy(user => user.Id).ToArray();
    }

    public UserResponse? GetById(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.GetValueOrDefault(id);
    }

    public UserResponse Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = new UserResponse(
            Interlocked.Increment(ref _nextId),
            request.Name,
            request.Email,
            DateTimeOffset.UtcNow);

        _users[user.Id] = user;
        return user;
    }

    public UserResponse? Update(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        while (_users.TryGetValue(id, out var existing))
        {
            var updated = existing with { Name = request.Name, Email = request.Email };
            if (_users.TryUpdate(id, updated, existing))
            {
                return updated;
            }
        }

        return null;
    }

    public bool Delete(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.TryRemove(id, out _);
    }
}
