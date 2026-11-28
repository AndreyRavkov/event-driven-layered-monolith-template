using System.Text.Json.Serialization;

namespace AR.Core.Events.Users;

public sealed class UsersListEvent : BaseDomainEvent
{
    [JsonIgnore]
    public override Type Type => typeof(UsersListEvent);

    public int Id { get; set; } = 101;
}
