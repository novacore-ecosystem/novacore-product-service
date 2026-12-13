namespace NovaCore.Product.Application.Features.Products.Commands.UpdateVariant;

public sealed class UpdateVariantValidator : AbstractValidator<UpdateVariantCommand>
{
    public UpdateVariantValidator()
    {
        RuleFor(x => x.Variant).NotNull();
        RuleFor(x => x.Variant.Pricing)
            .NotNull()
            .When(x => x.Variant is not null);
    }
}
