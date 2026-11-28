using AR.Core.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AR.Domain.Events;

public class OutboxMessageEntityMap : AuditableEntityMap<OutboxMessageEntity>
{
    protected override void ConfigureProperties(EntityTypeBuilder<OutboxMessageEntity> builder)
    {
        builder.ToTable("outbox_messages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd().IsRequired();
        builder.Property(x => x.EntityId).HasColumnName("entity_id").IsRequired(false);
        builder.Property(x => x.EventTypeName).HasColumnName("event_type_name").IsRequired(true);
        builder.Property(x => x.Payload).HasColumnName("payload").IsRequired();
        builder.Property(x => x.OccurredOn).HasColumnName("occurred_on").IsRequired();
        builder.Property(x => x.StatusId)
               .HasColumnName("status_id")
               .HasConversion<EnumToNumberConverter<EventStatus, int>>()
               .IsRequired();
        builder.Property(x => x.Attempts).HasColumnName("attempts").IsRequired();
        builder.Property(x => x.NextAttemptOn).HasColumnName("next_attempt_on").IsRequired(false);
        builder.Property(x => x.LockToken).HasColumnName("lock_token").IsRequired(false);
        builder.Property(x => x.LockedUntil).HasColumnName("locked_until").IsRequired(false);
        builder.Property(x => x.LastError).HasColumnName("last_error").IsRequired(false);
        builder.Property(x => x.CorrelationId).HasColumnName("correlation_id").IsRequired(false);
    }
}
