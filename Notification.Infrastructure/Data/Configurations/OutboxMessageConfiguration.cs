using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entity;

namespace Notification.Infrastructure.Data.Configurations;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessages>
{
    public void Configure(EntityTypeBuilder<OutboxMessages> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(x => x.EventType).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Payload).IsRequired().HasColumnType("nvarchar(max)");
        builder.Property(x => x.RoutingKey).HasMaxLength(200);
        builder.Property(x => x.LastError).HasMaxLength(2000);
        builder.Property(x => x.CorrelationId).HasMaxLength(100);

        builder.Property(x => x.OccurredAt).IsRequired();
        builder.Property(x => x.CreatedAtUtc).IsRequired();
        builder.Property(x => x.RetryCount).HasDefaultValue(0);

        builder.HasIndex(x => x.PublishedAtUtc);
        builder.HasIndex(x => new { x.PublishedAtUtc, x.RetryCount });
    }
}
