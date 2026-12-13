namespace NovaCore.Product.Application.Features.Products.Commands.SetProductOptions;

public sealed class SetProductOptionsValidator : AbstractValidator<SetProductOptionsCommand>
{
    public SetProductOptionsValidator()
    {
        RuleForEach(x => x.Options)
            .Must(x => x.ValueIds is { Count: > 0 })
            .WithMessage("Every choice needs at least one value.");
    }
}
