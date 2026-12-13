namespace NovaCore.Product.Application.Features.Products.Commands.SetProductRelations;

public sealed record SetProductRelationsCommand(
    Guid ProductId,
    IReadOnlyList<RelationData> Relations) : ICommand;
