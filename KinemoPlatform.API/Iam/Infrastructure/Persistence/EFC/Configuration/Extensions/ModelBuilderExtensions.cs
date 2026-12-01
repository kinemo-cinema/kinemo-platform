using KinemoPlatform.API.Iam.Domain.Model.Aggregates;
using KinemoPlatform.API.Iam.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace KinemoPlatform.API.Iam.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyIamConfiguration(this ModelBuilder builder)
    {
        var user = builder.Entity<User>();

        user.ToTable("iam_users", table =>
            table.HasCheckConstraint(
                "ck_iam_manager_slot",
                "(role = 'Manager' AND manager_slot IS NOT NULL AND manager_slot = 1) OR (role <> 'Manager' AND manager_slot IS NULL)"
            ));

        user.HasKey(u => u.Id);
        user.Property(u => u.Id).ValueGeneratedOnAdd();
        user.Property(u => u.Username).HasMaxLength(100).IsRequired();
        user.Property(u => u.NormalizedUsername).HasMaxLength(100).IsRequired();
        user.HasIndex(u => u.NormalizedUsername).IsUnique();
        user.Property(u => u.PasswordHash).HasMaxLength(100).IsRequired();
        user.Property(u => u.Role).HasMaxLength(20).IsRequired();
        user.Property(u => u.PasswordSetupHash).HasMaxLength(64);

        user.Property(u => u.ManagerSlot)
            .HasColumnName("manager_slot");

        user.HasIndex(u => u.ManagerSlot).IsUnique();

        user.Ignore(u => u.DomainEvents);

        var session = builder.Entity<TokenSession>();
        session.ToTable("iam_token_sessions");
        session.HasKey(s => s.Id);
        session.Property(s => s.Id).HasMaxLength(32);
        session.Property(s => s.ExpiresAt).IsRequired();
        session.HasIndex(s => s.ExpiresAt);

        session.HasOne<User>()
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}