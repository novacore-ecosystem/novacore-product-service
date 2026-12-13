namespace NovaCore.Product.Application.Features.Products.Commands.SetProductMedia;

public sealed class SetProductMediaValidator : AbstractValidator<SetProductMediaCommand>
{
    public SetProductMediaValidator()
    {
        RuleForEach(x => x.Media)
            .Must(x => Enum.IsDefined(x.Type))
            .WithMessage("Unknown kind of media.");
    }
}
