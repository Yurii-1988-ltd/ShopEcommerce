using Admin.Domain.Entities;

public interface IAdminUserRepository
{
    Task<AdminUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<AdminUser?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task AddAsync(AdminUser adminUser, CancellationToken cancellationToken);
    Task<bool>ExistsByEmailAsync(string email, CancellationToken cancellationToken);
    Task<List<AdminUser>>GetAllAsync(CancellationToken cancellationToken);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}