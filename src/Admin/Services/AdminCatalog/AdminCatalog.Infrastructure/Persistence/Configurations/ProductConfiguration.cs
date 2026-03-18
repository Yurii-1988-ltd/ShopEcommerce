
using AdminCatalog.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdminCatalog.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .IsRequired()
            .ValueGeneratedNever();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(35);

        builder.Property(p => p.PriceAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.PriceCurrency)
            .HasMaxLength(3)
            .IsRequired();

        builder.HasOne(p => p.Type)
            .WithMany()
            .HasForeignKey(p => p.TypeId);

        builder.HasOne(p => p.Brand)
            .WithMany()
            .HasForeignKey(p => p.BrandId);

        builder.Property(p => p.BrandId)
            .HasConversion(id => id.Value, value => new BrandId(value))
            .IsRequired();

        builder.Property(p => p.TypeId)
            .HasConversion(id => id.Value, value => new TypeId(value))
            .IsRequired();
    }
}
