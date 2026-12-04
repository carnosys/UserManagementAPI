using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Contracts;

/// <summary>Payload for updating a user's details.</summary>
public sealed record UpdateUserRequest
{
    /// <summary>The user's display name.</summary>
    [Required, MaxLength(200)]
    public required string Name { get; init; }

    /// <summary>The user's email address.</summary>
    [Required, EmailAddress, MaxLength(320)]
    public required string Email { get; init; }
}
