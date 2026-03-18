

namespace Admin.Infrastructure.Persistence.Congfiguration;

public sealed class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
{
    public void Configure(EntityTypeBuilder<AdminUser> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever()
            .IsRequired();
        builder.Property(u => u.Email).IsRequired().HasMaxLength(255);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.HasMany(u => u.Notes)
            .WithOne()
            .HasForeignKey(n => n.AdminUserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(u => u.Role).HasConversion(
            v => v.ToString(),
            v => (AdminUserRole)Enum.Parse(typeof(AdminUserRole), v));
        builder.Property(u => u.IsActive)
       .IsRequired();

        builder.Property(u => u.CreatedAt)
            .IsRequired();

        builder.Property(u => u.LastLogin);

    }
}
