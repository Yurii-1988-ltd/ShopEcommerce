using Admin.Domain.Entities;

public class AdminNote
{
    public Guid Id { get; private set; }
    public Guid AdminUserId { get; private set; }
    public AdminUser AdminUser { get; private set; } = null!;
    public string Content { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private AdminNote() { } // For EF Core

    public AdminNote(Guid adminUserId, string content)
    {
        Id = Guid.NewGuid();
        AdminUserId = adminUserId;
        Content = content;
    }
}