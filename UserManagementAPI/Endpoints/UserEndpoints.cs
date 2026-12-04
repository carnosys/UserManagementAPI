using Microsoft.AspNetCore.Http.HttpResults;
using UserManagementAPI.Contracts;
using UserManagementAPI.Services;

namespace UserManagementAPI.Endpoints;

public static class UserEndpoints
{
    public static WebApplication MapUserEndpoints(this WebApplication app)
    {
        var users = app.MapGroup("/api/users")
            .WithTags("Users");

        users.MapGet("/", (IUserService service, CancellationToken cancellationToken) =>
                TypedResults.Ok(service.GetAll(cancellationToken)))
            .WithName("GetUsers")
            .WithSummary("List users")
            .WithDescription("Returns all users.")
            .Produces<IReadOnlyList<UserResponse>>(StatusCodes.Status200OK);

        users.MapGet("/{id:int}", Results<Ok<UserResponse>, NotFound> (
                int id, IUserService service, CancellationToken cancellationToken) =>
            {
                var user = service.GetById(id, cancellationToken);
                return user is null ? TypedResults.NotFound() : TypedResults.Ok(user);
            })
            .WithName("GetUserById")
            .WithSummary("Get a user by ID")
            .WithDescription("Returns the user with the specified ID.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        users.MapPost("/", (CreateUserRequest request, IUserService service, CancellationToken cancellationToken) =>
            {
                var user = service.Create(request, cancellationToken);
                return TypedResults.Created($"/api/users/{user.Id}", user);
            })
            .WithName("CreateUser")
            .WithSummary("Create a user")
            .WithDescription("Creates a user and returns the new resource.")
            .Produces<UserResponse>(StatusCodes.Status201Created);

        users.MapPut("/{id:int}", Results<Ok<UserResponse>, NotFound> (
                int id, UpdateUserRequest request, IUserService service, CancellationToken cancellationToken) =>
            {
                var user = service.Update(id, request, cancellationToken);
                return user is null ? TypedResults.NotFound() : TypedResults.Ok(user);
            })
            .WithName("UpdateUser")
            .WithSummary("Update a user")
            .WithDescription("Replaces the name and email address of the specified user.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        users.MapDelete("/{id:int}", Results<NoContent, NotFound> (
                int id, IUserService service, CancellationToken cancellationToken) =>
                service.Delete(id, cancellationToken)
                    ? TypedResults.NoContent()
                    : TypedResults.NotFound())
            .WithName("DeleteUser")
            .WithSummary("Delete a user")
            .WithDescription("Deletes the user with the specified ID.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
