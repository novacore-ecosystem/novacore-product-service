using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Contract.Products.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;
using NovaCore.Product.Application.Features.Products.Commands.CreateProduct;
using NovaCore.Product.Domain.Products;
using NovaCore.Product.Domain.Products.Enums;
using NovaCore.Product.Domain.Products.ValueObjects;
using NovaCore.Product.Domain.Catalog.ValueObjects;
using NovaCore.Product.Domain.Common;
using NovaCore.Product.Domain.Definitions.ValueObjects;

namespace NovaCore.Product.UnitTests.Application;

public sealed class CreateProductHandlerTests
{
    private readonly IProductReadService _readService = Substitute.For<IProductReadService>();
    private readonly IProductWriteService _writeService = Substitute.For<IProductWriteService>();
    private readonly IEventOutbox _outbox = Substitute.For<IEventOutbox>();
    private ProductItem? _saved;

    public CreateProductHandlerTests()
    {
        _readService
            .ListTakenSkusAsync(default!, default, default)
            .ReturnsForAnyArgs([]);
        _writeService
            .When(x => x.AddAsync(
                Arg.Any<ProductItem>(),
                Arg.Any<CancellationToken>()))
            .Do(call => _saved = call.Arg<ProductItem>());
        _readService
            .FindAsync(default, default)
            .ReturnsForAnyArgs(_ => _saved);
    }

    [Fact]
    public async Task A_name_and_a_price_are_enough_to_create_a_product()
    {
        var command = Command("Sáp vuốt tóc", ProductKind.Physical);

        await Handler().Handle(command);

        _saved.ShouldNotBeNull();
        _saved.Slug.Value.ShouldBe("sap-vuot-toc");
        var variant = _saved.Variants.ShouldHaveSingleItem();
        variant.Price.ShouldBe(100_000);
        variant.Currency.ShouldBe("VND");
        variant.TracksStock.ShouldBeTrue();
    }

    [Fact]
    public async Task A_service_does_not_count_stock_and_is_still_announced()
    {
        var command = Command("Cắt tóc", ProductKind.Service);

        await Handler().Handle(command);

        await _outbox.Received(1).EnqueueAsync(
            Arg.Is<VariantCreatedIntegrationEvent>(x => !x!.TracksStock && x.ProductKind == "Service"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_chosen_slug_that_is_taken_is_refused()
    {
        _readService
            .IsSlugTakenAsync(default!, default, default)
            .ReturnsForAnyArgs(true);
        var command = Command(
            "Lược",
            ProductKind.Physical) with { Slug = "luoc" };

        await Should.ThrowAsync<ConflictException>(() => Handler()
            .Handle(command));
    }

    [Fact]
    public async Task A_generated_slug_that_is_taken_gets_a_suffix()
    {
        _readService
            .IsSlugTakenAsync(
                Arg.Any<ProductSlug>(),
                Arg.Any<Guid?>(),
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Handler().Handle(Command("Lược", ProductKind.Physical));

        _saved!.Slug.Value.ShouldStartWith("luoc-");
    }

    private static CreateProductCommand Command(
        string name,
        ProductKind kind)
        => new(
            new ProductData(name, kind),
            Slug: null,
            Price: 100_000,
            Currency: null,
            TracksStock: null,
            Variant: null);

    private CreateProductHandler Handler()
    {
        var references = new ProductReferences(
            Substitute.For<ICatalogStore>(),
            _readService);
        var publisher = new ProductChangePublisher(_readService, _outbox);

        return new CreateProductHandler(
            _readService,
            _writeService,
            references,
            publisher,
            Options.Create(new ProductSettings()));
    }
}
