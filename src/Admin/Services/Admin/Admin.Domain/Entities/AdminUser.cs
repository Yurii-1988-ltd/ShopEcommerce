

namespace Admin.Domain.Entities;

public sealed class AdminUser
{
    #region  properties
    public Guid Id{ get; private set; } 
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public AdminUserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; private set; } 

    private readonly List<AdminNote>_notes = new();
    public IReadOnlyCollection<AdminNote> Notes => _notes.AsReadOnly();
    #endregion
    public AdminUser( string email, string firstName, string lastName, string passwordHash, 
    AdminUserRole role)
    {
        Id = Guid.NewGuid();
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        PasswordHash = passwordHash;
        Role = role;
     
    }
    #region simple methods
    public void UpdateRole(AdminUserRole newRole)
    {
        Role = newRole;
       _notes.Add(new AdminNote(Id, $"Role changed to {Role} at {DateTime.UtcNow:u}"));
    }
    public void UpdateLastLogin()
    {
        LastLogin = DateTime.UtcNow;
    }
    public void AddNote(string note)
    {
        if(!string.IsNullOrWhiteSpace(note))
        _notes.Add(new AdminNote(Id, $"{DateTime.UtcNow:u}: {note}"));
    }
    public void IsActivate() => IsActive = true;
    public void IsDeactivate() => IsActive = false;
    #endregion
}
