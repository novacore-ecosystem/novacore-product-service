namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateSpecification;

public sealed record CreateSpecificationCommand(
    Guid GroupId,
    string Code,
    AttributeDataType DataType,
    string Name,
    string? Description,
    string? Unit,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand<Guid>;
