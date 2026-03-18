

using Admin.Application.Common;
using MediatR;

namespace Admin.Application.Features.Queries
{
    public record GetByIdAdminUserQuery(Guid Id): IRequest<Result<AdminUserDTO>>;
    
}
