using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListTags;

public sealed record ListTagsQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<TagDto>>;
