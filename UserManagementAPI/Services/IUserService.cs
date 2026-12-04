using UserManagementAPI.Contracts;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IReadOnlyList<UserResponse> GetAll(CancellationToken cancellationToken);
    UserResponse? GetById(int id, CancellationToken cancellationToken);
    UserResponse Create(CreateUserRequest request, CancellationToken cancellationToken);
    UserResponse? Update(int id, UpdateUserRequest request, CancellationToken cancellationToken);
    bool Delete(int id, CancellationToken cancellationToken);
}
