using NovaCore.Product.Domain.Products.Enums;

namespace NovaCore.Product.Domain.Products.ValueObjects;

public sealed record OptionData(
    Guid OptionDefinitionId,
    IReadOnlyList<Guid> ValueIds);

public sealed record SpecificationData(
    Guid DefinitionId,
    string Value);

public sealed record MediaData(
    MediaType Type,
    string Url,
    string? ThumbnailUrl = null,
    string? Alt = null,
    string? Title = null,
    Guid? VariantId = null,
    bool IsPrimary = false);

public sealed record RelationData(
    Guid TargetProductId,
    RelationType Type);

public sealed record BundleItemData(
    Guid ComponentProductId,
    Guid ComponentVariantId,
    int Quantity,
    string? Note = null);
