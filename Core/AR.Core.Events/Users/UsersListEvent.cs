namespace AR.Core.Events.Users;

public sealed class UsersListEvent : BaseDomainEvent
{
    public override Type Type => typeof(UsersListEvent);

    public int Id { get; set; } = 101;
}
