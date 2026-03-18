

using Infrastructure.Messages.Events;

namespace Infrastructure.Messages.Interfaces;

public interface IEventBus
{
    Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
        where T : BaseIntegrationEvent;
    //void Subscribe<TEvent, THandler>()
    //   where TEvent : BaseIntegrationEvent
    //   where THandler : IIntegrationEventHandler<TEvent>;
}
