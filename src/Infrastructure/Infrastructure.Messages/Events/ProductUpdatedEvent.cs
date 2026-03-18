using Infrastructure.Messages.Events;

public record ProductUpdatedEvent(
    Guid ProductId,
    string Name,
    string Summary,
    string Description,
    string ImageFile,
    string BrandId,
  //  string BrandName,
    string TypeId,
  //  string TypeName,
    decimal Price,
    string Currency,
    string Status,
    DateTimeOffset UpdatedAt
) : BaseIntegrationEvent;