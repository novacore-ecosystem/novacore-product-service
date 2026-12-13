namespace NovaCore.Product.Application.Features.Products.Commands.AddVariant;

public sealed class AddVariantValidator : AbstractValidator<AddVariantCommand>
{
    public AddVariantValidator()
    {
        RuleFor(x => x.Variant).NotNull();
        RuleFor(x => x.Variant.Pricing)
            .NotNull()
            .When(x => x.Variant is not null);
    }
}
