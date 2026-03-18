
using Admin.Domain.Entities;
using System.Linq.Expressions; // or the appropriate namespace where AdminUser is located

namespace Admin.Application.DTOs;
   public static class AdminUserMapper
{
    public static AdminUserDTO ToDTO(this AdminUser user)
    {
        return new AdminUserDTO
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLogin = user.LastLogin,
            Notes = user.Notes.Select(n => n.Content).ToList()
        };
    }
    
}

