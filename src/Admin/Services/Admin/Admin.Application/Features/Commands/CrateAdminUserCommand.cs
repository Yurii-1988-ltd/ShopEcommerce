using Admin.Application.Common;
using MediatR;

public record CreateAdminUserCommand(string Email,
                                    string FirstName,
                                    string LastName,
                                    string PasswordHash,
                                    AdminUserRole Role) : IRequest<Result<Guid>>;