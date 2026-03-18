

using AdminCatalog.Application.DTO;
using MediatR;

namespace AdminCatalog.Application.Features.GetById;

public record GetProductCommand(Guid Id) : IRequest<ProductDTO>;

