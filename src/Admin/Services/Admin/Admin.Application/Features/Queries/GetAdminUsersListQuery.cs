

namespace Admin.Application.Features.Queries;

public  record  GetAdminUsersListQuery: IRequest<Result<List<AdminUserDTO>>>;

