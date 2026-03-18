


using Admin.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Admin.Application.Features.Queries;

public sealed class GetAdminUsersListQueryHandler : IRequestHandler<GetAdminUsersListQuery, Result<List<AdminUserDTO>>>
{
    private readonly IAdminUserRepository _adminUserRepository;
    private readonly AdminDbContext _context;
    public GetAdminUsersListQueryHandler(IAdminUserRepository adminUserRepository,
        AdminDbContext context)
    {
        _adminUserRepository = adminUserRepository;
        _context = context;
    }

    public async Task<Result<List<AdminUserDTO>>> Handle(GetAdminUsersListQuery request, CancellationToken cancellationToken)
    {
       var admins  = await _context.AdminUsers
            .AsNoTracking().Select(AdminUserDTO.Projection)
            .ToListAsync(cancellationToken);
        return Result<List<AdminUserDTO>>.Success(admins);
    }
}
