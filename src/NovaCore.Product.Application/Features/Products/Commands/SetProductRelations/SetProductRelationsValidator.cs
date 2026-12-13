namespace NovaCore.Product.Application.Features.Products.Commands.SetProductRelations;

public sealed class SetProductRelationsValidator : AbstractValidator<SetProductRelationsCommand>
{
    public SetProductRelationsValidator()
    {
        RuleForEach(x => x.Relations)
            .Must(x => Enum.IsDefined(x.Type))
            .WithMessage("Unknown kind of relation.");
    }
}
