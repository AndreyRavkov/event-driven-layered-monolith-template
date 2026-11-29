using System.Text.Json.Serialization;

namespace AR.Core.Events;

public abstract class BaseDomainEvent
{
    [JsonIgnore]
    public abstract Type Type { get; }

    [JsonIgnore]
    public DateTime OccuredOn { get; init; } = DateTime.UtcNow;
}
