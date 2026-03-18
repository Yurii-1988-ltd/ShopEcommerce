



namespace Admin.Application.Features.Handlers;

public sealed class CreateAdminUserHandler : IRequestHandler<CreateAdminUserCommand, Result<Guid>>
{
    private readonly IAdminUserRepository _adminUserRepository;

    public CreateAdminUserHandler(IAdminUserRepository adminUserRepository)
    {
        _adminUserRepository = adminUserRepository;
       
    }

    public async Task<Result<Guid>> Handle(CreateAdminUserCommand request, CancellationToken cancellationToken)
    {
        if (await _adminUserRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            return Result<Guid>.Failure("Admin already exist");
        var admin = new AdminUser(request.Email,
                                   request.FirstName,
                                   request.LastName,
                                   request.PasswordHash,
                                   request.Role);
        await _adminUserRepository.AddAsync(admin, cancellationToken);
       await _adminUserRepository.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(admin.Id);
    }
}
