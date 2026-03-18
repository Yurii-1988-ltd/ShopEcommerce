namespace AdminCatalog.Infrastructure.Persistence.Configurations;

public sealed class ProductTypeConfiguration : IEntityTypeConfiguration<ProductType>
{
    public void Configure(EntityTypeBuilder<ProductType> builder)
    {
        builder.HasKey(pt => pt.Id);
        builder.Property(pt => pt.Id)
            .ValueGeneratedNever().HasConversion(x => x.Value, value => new TypeId(value));
        builder.Property(pt => pt.Name)
            .IsRequired()
            .HasMaxLength(25);
        
    }
}
