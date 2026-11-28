using System.Text.Json.Serialization;

namespace AR.Core.Events.Users;

public sealed class UserLoginEvent : BaseDomainEvent
{
    [JsonIgnore]
    public override Type Type => typeof(UserLoginEvent);

    public int Id { get; init; } = 1001;
}
