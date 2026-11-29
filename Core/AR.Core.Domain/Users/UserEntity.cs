using JetBrains.Annotations;

namespace AR.Domain.Users;

[UsedImplicitly]
public class UserEntity : AuditableEntity
{
    public int Id { get; init; }
    public required string Name { get; init; }
}
