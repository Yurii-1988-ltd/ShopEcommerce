

public class AdminUserRepository : IAdminUserRepository
{
    private readonly AdminDbContext _context;

    public AdminUserRepository(AdminDbContext context)
    {
        _context = context;
    }

    public async Task<AdminUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.AdminUsers
            .Include(u => u.Notes)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<AdminUser?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task AddAsync(AdminUser adminUser, CancellationToken cancellationToken)
    {
        await _context.AdminUsers.AddAsync(adminUser, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _context.AdminUsers.AnyAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<List<AdminUser>> GetAllAsync(CancellationToken cancellationToken)
                =>await _context.AdminUsers.ToListAsync(cancellationToken);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => await _context.SaveChangesAsync(cancellationToken);
}