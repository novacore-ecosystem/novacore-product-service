namespace NovaCore.Product.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Product).NotNull();
        RuleFor(x => x.Product.Kind)
            .IsInEnum()
            .When(x => x.Product is not null);
    }
}
