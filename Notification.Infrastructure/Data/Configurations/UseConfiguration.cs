using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entity;

namespace Notification.Infrastructure.Data.Configurations;

public class UseConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserName).IsRequired().HasMaxLength(100);

        builder.Property(x => x.Email).IsRequired().HasMaxLength(200);

        builder.Property(x => x.PhoneNumber).HasMaxLength(20);

        builder.HasMany(x => x.UserNotifications).WithOne(x => x.User).HasForeignKey(x => x.UserId);
    }
}
