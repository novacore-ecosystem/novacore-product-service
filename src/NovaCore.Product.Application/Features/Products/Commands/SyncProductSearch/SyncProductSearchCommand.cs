namespace NovaCore.Product.Application.Features.Products.Commands.SyncProductSearch;

public sealed record SyncProductSearchCommand(Guid ProductId) : ICommand;
