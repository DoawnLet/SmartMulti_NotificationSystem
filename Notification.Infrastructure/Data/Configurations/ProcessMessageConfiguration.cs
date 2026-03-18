using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entity;

namespace Notification.Infrastructure.Data.Configurations;

public class ProcessMessageConfiguration : IEntityTypeConfiguration<ProcessMessage>
{
    public void Configure(EntityTypeBuilder<ProcessMessage> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(x => x.MessageId).IsRequired();
        builder.Property(x => x.ConsumerName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.ProcessedAt).IsRequired();

        builder.HasIndex(x => new { x.MessageId, x.ConsumerName }).IsUnique();
    }
}
