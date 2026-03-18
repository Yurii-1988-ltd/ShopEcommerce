

using Infrastructure.Messages.Events;

namespace Infrastructure.Messages.Interfaces;

public interface IIntegrationEventHandler<in TEvent>
    where TEvent : BaseIntegrationEvent
{
    Task Handle(TEvent @event, CancellationToken cancellationToken = default);
}
