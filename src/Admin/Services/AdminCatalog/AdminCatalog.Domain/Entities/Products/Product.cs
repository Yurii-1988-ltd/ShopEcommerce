using System;
using AdminCatalog.Domain.Enums;
using AdminCatalog.Domain.ValueObjects;

namespace AdminCatalog.Domain.Entities.Products;

public class Product
{
    public Guid Id { get; set; } // EF Core uuid
    public string Name { get; set; }
    public string Summary { get; set; }
    public string Description { get; set; }
    public string ImageFile { get; set; }

    // Value Objects
    public BrandId BrandId { get; set; }
    public ProductBrand Brand { get; set; }

    public TypeId TypeId { get; set; }
    public ProductType Type { get; set; }

    public ProductStatus Status { get; private set; } = ProductStatus.Active;

    public decimal PriceAmount { get; set; } 
    public string PriceCurrency { get; set; }

    public DateTimeOffset CreateDate { get; set; } = DateTimeOffset.UtcNow;

    private Product() { } // EF Core

    // -----------------------
    // Factory method
    // -----------------------
    public static Product Create(
        string name,
        string summary,
        string description,
        string imageFile,
        BrandId brandId,
        TypeId typeId,
        Money price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required");

        if (string.IsNullOrWhiteSpace(summary))
            throw new ArgumentException("Summary is required");

        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            Summary = summary,
            Description = description,
            ImageFile = imageFile,
            BrandId = brandId,
            TypeId = typeId,
            PriceAmount = price.Amount,
            PriceCurrency = price.Currency,
            CreateDate = DateTimeOffset.UtcNow,
            Status = ProductStatus.Active
        };
    }

    // -----------------------
    // Update method
    // -----------------------
    public void Update(
        string name,
        string summary,
        string description,
        string imageFile,
        BrandId brandId,
        TypeId typeId,
        Money price)
    {
        Name = name;
        Summary = summary;
        Description = description;
        ImageFile = imageFile;
        BrandId = brandId;
        TypeId = typeId;
        PriceAmount = price.Amount;
        PriceCurrency = price.Currency;
        CreateDate = DateTimeOffset.UtcNow;
    }

    // -----------------------
    // Status methods
    // -----------------------
    public void Activate()
    {
        if (Status == ProductStatus.Archived)
            throw new InvalidOperationException("Cannot activate archived product");
        Status = ProductStatus.Active;
    }

    public void Deactivate()
    {
        Status = ProductStatus.InActive;
    }

    public void MarkOutOfStock()
    {
        Status = ProductStatus.OutOfStock;
    }

    public void Archive()
    {
        Status = ProductStatus.Archived;
    }

    // -----------------------
    // Helper to get Money
    // -----------------------
    public Money Price => new Money(PriceAmount, PriceCurrency);
}