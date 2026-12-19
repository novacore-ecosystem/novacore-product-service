using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Product.Domain.Products;
using NovaCore.Product.Domain.Products.Enums;
using NovaCore.Product.Domain.Products.ValueObjects;
using NovaCore.Product.Domain.Catalog.ValueObjects;
using NovaCore.Product.Domain.Common;
using NovaCore.Product.Domain.Definitions.ValueObjects;

namespace NovaCore.Product.UnitTests.Domain;

public class ProductItemTests
{
    private static readonly Pricing _pricing = new(100, "vnd");

    [Fact]
    public void Removing_a_bundle_lets_go_of_what_it_was_made_of()
    {
        var product = CreateProduct();
        var variant = product.Variants.Single();
        product.SetBundleItems(
            variant.Id,
            [new BundleItemData(
                Guid.NewGuid(),
                Guid.NewGuid(),
                1)]);

        product.MarkDeleted();

        variant.BundleItems.ShouldBeEmpty();
    }

    [Fact]
    public void A_new_product_is_a_draft_with_one_default_variant()
    {
        var product = CreateProduct();

        product.Status.ShouldBe(ProductStatus.Draft);
        product.Variants.ShouldHaveSingleItem().IsDefault.ShouldBeTrue();
    }

    [Fact]
    public void A_variant_gets_a_sku_and_an_upper_case_currency()
    {
        var variant = CreateProduct().Variants.Single();

        variant.Sku.ShouldStartWith("SKU-");
        variant.Currency.ShouldBe("VND");
    }

    [Fact]
    public void A_price_can_be_left_open()
    {
        var product = ProductItem.Create(
            ProductSlug.Create("consulting"),
            new ProductData("Consulting", ProductKind.Service),
            new VariantData(
                "Consulting",
                new Pricing(Price: null, "USD"),
                TracksStock: false));

        product.Variants.Single().Price.ShouldBeNull();
    }

    [Fact]
    public void The_last_variant_cannot_be_removed()
    {
        var product = CreateProduct();

        Should.Throw<InvalidStateException>(() => product.RemoveVariant(
            product.Variants.Single().Id));
    }

    [Fact]
    public void Removing_the_default_variant_promotes_another()
    {
        var product = CreateProduct();
        var first = product.Variants.Single();
        var second = product.AddVariant(Variant("Large", "L-1"));

        product.RemoveVariant(first.Id);

        second.IsDefault.ShouldBeTrue();
    }

    [Fact]
    public void Two_variants_cannot_share_a_sku()
    {
        var product = CreateProduct();
        product.AddVariant(Variant("Large", "L-1"));

        Should.Throw<BusinessRuleException>(() => product.AddVariant(
            Variant("Other", "l-1")));
    }

    [Fact]
    public void A_variant_takes_only_offered_values_and_one_of_each_choice()
    {
        var product = CreateProduct();
        var red = Guid.CreateVersion7();
        var blue = Guid.CreateVersion7();
        product.SetOptions([new OptionData(
            Guid.CreateVersion7(),
            [red, blue])]);

        Should.Throw<InvalidStateException>(() => product.AddVariant(
            Variant("Green", "G", Guid.CreateVersion7())));
        Should.Throw<InvalidStateException>(() => product.AddVariant(
            Variant("Both", "B", red, blue)));
        product.AddVariant(Variant("Red", "R", red));
        Should.Throw<BusinessRuleException>(() => product.AddVariant(
            Variant("Red again", "R2", red)));
    }

    [Fact]
    public void A_bundle_keeps_its_parts_in_order_with_their_notes()
    {
        var product = CreateProduct();
        var variantId = product.Variants.Single().Id;

        product.SetBundleItems(
            variantId,
            [
                new BundleItemData(
                    Guid.CreateVersion7(),
                    Guid.CreateVersion7(),
                    1,
                    "Step 1"),
                new BundleItemData(
                    Guid.CreateVersion7(),
                    Guid.CreateVersion7(),
                    2,
                    "Step 2"),
            ]);

        var variant = product.GetVariant(variantId);
        variant.IsBundle.ShouldBeTrue();
        variant.BundleItems
            .OrderBy(x => x.SortOrder)
            .Select(x => x.Note)
            .ShouldBe(["Step 1", "Step 2"]);
    }

    [Fact]
    public void A_bundle_cannot_contain_itself()
    {
        var product = CreateProduct();
        var variantId = product.Variants.Single().Id;
        var item = new BundleItemData(
            product.Id,
            variantId,
            1);

        Should.Throw<InvalidStateException>(() => product.SetBundleItems(
            variantId,
            [item]));
    }

    [Fact]
    public void An_archived_product_cannot_be_published()
    {
        var product = CreateProduct();
        product.Archive();

        Should.Throw<InvalidStatusException>(() => product.Publish(DateTime.UtcNow));
    }

    private static ProductItem CreateProduct()
        => ProductItem.Create(
            ProductSlug.Create("wax"),
            new ProductData("Wax", ProductKind.Physical),
            new VariantData(
                "Wax",
                _pricing,
                TracksStock: true));

    private static VariantData Variant(
        string name,
        string sku,
        params Guid[] valueIds)
        => new(
            name,
            _pricing,
            TracksStock: true,
            Sku: sku,
            OptionValueIds: valueIds);
}
