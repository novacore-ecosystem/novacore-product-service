namespace NovaCore.Product.Application.Features.Products.DTOs;

public sealed record PublishedBrandDto(
    Guid Id,
    string Name,
    string Slug,
    string LogoUrl);

public sealed record PublishedBundleItemDto(
    Guid ProductId,
    Guid VariantId,
    string Name,
    int Quantity,
    string Note);

public sealed record PublishedWarrantyDto(
    string Name,
    string Description,
    WarrantyType Type,
    int Duration,
    DurationUnit DurationUnit);

public sealed record PublishedVariantDto(
    Guid Id,
    string Name,
    string Sku,
    decimal? Price,
    decimal? CompareAtPrice,
    string Currency,
    bool IsDefault,
    IReadOnlyList<Guid> OptionValueIds,
    StockDto Stock,
    PublishedWarrantyDto? Warranty,
    IReadOnlyList<PublishedBundleItemDto> BundleItems);

public sealed record PublishedChoiceValueDto(
    Guid Id,
    string Name);

public sealed record PublishedChoiceDto(
    Guid Id,
    string Name,
    IReadOnlyList<PublishedChoiceValueDto> Values);

public sealed record PublishedSpecificationDto(
    string Group,
    string Name,
    string Value,
    string Unit);

public sealed record PublishedProductDto(
    Guid Id,
    string Name,
    string Slug,
    ProductKind Kind,
    string Summary,
    string Description,
    bool IsFeatured,
    string SeoTitle,
    string SeoDescription,
    PublishedBrandDto? Brand,
    IReadOnlyList<PublishedVariantDto> Variants,
    IReadOnlyList<PublishedChoiceDto> Options,
    IReadOnlyList<PublishedSpecificationDto> Specifications,
    IReadOnlyList<MediaDto> Media,
    IReadOnlyList<Guid> CategoryIds,
    IReadOnlyList<Guid> TagIds,
    IReadOnlyList<PublishedProductListItemDto> Related);
