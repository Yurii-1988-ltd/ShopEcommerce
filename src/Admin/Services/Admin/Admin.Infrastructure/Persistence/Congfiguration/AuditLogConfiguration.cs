
public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever()
            .IsRequired();

            builder.Property(x => x.Action)
                  .IsRequired()
                  .HasMaxLength(200);

            builder.Property(x => x.EntityName)
                  .HasMaxLength(200);
            

            builder.Property(x => x.EntityId)
                  .HasMaxLength(100);
            builder.HasOne(x => x.AdminUser)
                  .WithMany()
                  .HasForeignKey(x => x.AdminUserId)
                  .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.CreateAt)
                  .IsRequired()
                  .HasDefaultValueSql("NOW()");
    }
}