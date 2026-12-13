namespace NovaCore.Product.Application.Features.Products.Commands.SetProductTags;

public sealed record SetProductTagsCommand(
    Guid ProductId,
    IReadOnlyList<Guid> TagIds) : ICommand;
