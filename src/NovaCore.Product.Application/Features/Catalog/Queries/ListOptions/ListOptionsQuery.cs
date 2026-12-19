using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListOptions;

public sealed record ListOptionsQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<OptionDto>>;
