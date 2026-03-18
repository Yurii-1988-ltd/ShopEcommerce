public sealed class AdminNoteConfiguration : IEntityTypeConfiguration<AdminNote>
{
    public void Configure(EntityTypeBuilder<AdminNote> builder)
    {
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).ValueGeneratedNever()
            .IsRequired();
        builder.Property(n => n.Content).IsRequired().HasMaxLength(1000);
        builder.HasOne(n => n.AdminUser)
            .WithMany(u => u.Notes)
            .HasForeignKey(n => n.AdminUserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(n => n.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("NOW()");
    }
}