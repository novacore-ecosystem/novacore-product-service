namespace NovaCore.Product.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Product).NotNull();
        RuleFor(x => x.Product.Kind)
            .IsInEnum()
            .When(x => x.Product is not null);
        RuleFor(x => x.Variant!.Pricing)
            .NotNull()
            .When(x => x.Variant is not null);
    }
}
