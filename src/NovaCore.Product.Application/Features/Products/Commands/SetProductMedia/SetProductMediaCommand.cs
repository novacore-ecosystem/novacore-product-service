namespace NovaCore.Product.Application.Features.Products.Commands.SetProductMedia;

public sealed record SetProductMediaCommand(
    Guid ProductId,
    IReadOnlyList<MediaData> Media) : ICommand;
