using System.Linq.Expressions;

public sealed class AdminUserDTO
{
    public Guid Id{ get; init; }
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? LastLogin { get; init; }
    public IReadOnlyCollection<string> Notes { get; init; } = Array.Empty<string>();
    public static Expression<Func<AdminUser, AdminUserDTO>> Projection
        => user => new AdminUserDTO
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLogin = user.LastLogin,
            Notes = user.Notes
            .Select(n => n.Content).ToList()
        };
}