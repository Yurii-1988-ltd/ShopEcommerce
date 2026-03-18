

namespace Admin.Domain.Entities;

public sealed class AuditLog
{
    public Guid Id { get; private set; }
    public Guid AdminUserId { get; private set; }
    public AdminUser AdminUser { get; private set; } = null!;
    public string Action { get; private set; } = string.Empty;
    public string? EntityName { get; private set; }
    public string? EntityId { get; private set; }
    public DateTime CreateAt { get; private set; } = DateTime.UtcNow;
    public string? Details { get; private set; }

    public AuditLog(Guid adminUserId, string action, string? entityName = null, string? entityId = null, string? details = null)
    {
        Id = Guid.NewGuid();
        AdminUserId = adminUserId;
        Action = action;
        EntityName = entityName;
        EntityId = entityId;
        Details = details;
    }
}
