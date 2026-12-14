using Domain.DomainShared;
using Domain.Ports.Events.Properties;

namespace Domain.BoundedContext.Sample.Events;

public record TestCreatedDomainEvent(Guid TestId, string Name) : DomainEvent, IDomainEvent
{
}
