using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;
using NovaCore.Product.Application.Features.Products.Commands.SetBundleItems;

namespace NovaCore.Product.UnitTests.Application;

public sealed class SetBundleItemsHandlerTests
{
    private readonly IProductReadService _readService = Substitute.For<IProductReadService>();
    private readonly IProductWriteService _writeService = Substitute.For<IProductWriteService>();

    [Fact]
    public async Task A_variant_used_by_a_bundle_cannot_become_a_bundle()
    {
        _readService
            .IsInBundleAsync(default!, default)
            .ReturnsForAnyArgs(true);
        var command = Command(new BundleLineInput(Guid.NewGuid(), 1));

        await Should.ThrowAsync<ConflictException>(() => Handler()
            .Handle(command));
    }

    [Fact]
    public async Task An_unknown_variant_is_refused()
    {
        _readService
            .ListVariantsAsync(default!, default)
            .ReturnsForAnyArgs([]);
        var command = Command(new BundleLineInput(Guid.NewGuid(), 1));

        await Should.ThrowAsync<NotFoundException>(() => Handler()
            .Handle(command));
    }

    private static SetBundleItemsCommand Command(BundleLineInput line)
        => new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            [line]);

    private SetBundleItemsHandler Handler()
    {
        var references = new ProductReferences(
            Substitute.For<ICatalogStore>(),
            _readService);
        var publisher = new ProductChangePublisher(
            _readService,
            Substitute.For<IEventOutbox>());

        return new SetBundleItemsHandler(
            _readService,
            _writeService,
            references,
            publisher);
    }
}
