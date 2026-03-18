namespace Infrastructure.Messages.Events;

public record PaymentCompletedEvent: BaseIntegrationEvent
{
    public Guid OrderId { get; set; }
    public string UserName { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
}
