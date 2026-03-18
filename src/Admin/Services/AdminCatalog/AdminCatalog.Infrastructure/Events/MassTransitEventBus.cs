

using Infrastructure.Messages.Events;
using Infrastructure.Messages.Interfaces;
using MassTransit;

namespace AdminCatalog.Infrastructure.Events;

public class MassTransitEventBus : IEventBus
{
    private readonly IPublishEndpoint _publishEndpoint;
    public MassTransitEventBus(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }
    public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where
        T : BaseIntegrationEvent
    {
        await _publishEndpoint.Publish(@event, cancellationToken);
    }

    //public void Subscribe<TEvent, THandler>()
    //    where TEvent : BaseIntegrationEvent
    //    where THandler : IIntegrationEventHandler<TEvent>
    //{
    //    throw new NotImplementedException();
    //}
}
