namespace NovaCore.Product.Application.Features.Products.Commands.SetProductCollections;

public sealed record SetProductCollectionsCommand(
    Guid ProductId,
    IReadOnlyList<Guid> CollectionIds) : ICommand;
