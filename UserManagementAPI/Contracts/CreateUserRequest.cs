using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Contracts;

/// <summary>Payload for creating a user.</summary>
public sealed record CreateUserRequest
{
    /// <summary>The user's display name.</summary>
    [Required, MaxLength(200)]
    public required string Name { get; init; }

    /// <summary>The user's email address.</summary>
    [Required, EmailAddress, MaxLength(320)]
    public required string Email { get; init; }
}
