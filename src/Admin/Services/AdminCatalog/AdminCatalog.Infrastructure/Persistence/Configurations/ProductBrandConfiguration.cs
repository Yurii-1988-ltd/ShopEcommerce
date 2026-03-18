


namespace AdminCatalog.Infrastructure.Persistence.Configurations;

public sealed class ProductBrandConfiguration : IEntityTypeConfiguration<ProductBrand>
{
    public void Configure(EntityTypeBuilder<ProductBrand> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, value => new BrandId(value))
            .ValueGeneratedNever()
            .IsRequired();
        




    }
}
