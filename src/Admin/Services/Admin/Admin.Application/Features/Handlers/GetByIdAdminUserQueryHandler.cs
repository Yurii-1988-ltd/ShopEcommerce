


namespace Admin.Application.Features.Handlers;

public sealed class GetByIdAdminUserQueryHandler : IRequestHandler<GetByIdAdminUserQuery, Result<AdminUserDTO>>
{
    private readonly IAdminUserRepository _adminUserRepository;
    public GetByIdAdminUserQueryHandler(IAdminUserRepository adminUserRepository)
    {
        _adminUserRepository = adminUserRepository;
    }

    public async Task<Result<AdminUserDTO>> Handle(GetByIdAdminUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _adminUserRepository.GetByIdAsync(request.Id,cancellationToken);
        if (user == null)
            return Result<AdminUserDTO>.Failure("Not Found");
        return Result<AdminUserDTO>.Success(user.ToDTO());
    }
}
