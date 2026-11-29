namespace AR.Core.Events.Users;

public sealed class UserLoginEvent : BaseDomainEvent
{
    public override Type Type => typeof(UserLoginEvent);

    public int Id { get; init; } = 1001;
}
