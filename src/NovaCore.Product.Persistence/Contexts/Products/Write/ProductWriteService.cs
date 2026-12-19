using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Domain.Products.ValueObjects;
using NovaCore.Product.Persistence.Contexts.Products.Repositories;

namespace NovaCore.Product.Persistence.Contexts.Products.Write;

public sealed class ProductWriteService(
    IProductItemRepository repository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IProductWriteService, IPersistenceService
{
    public async Task AddAsync(
        ProductItem product,
        CancellationToken ct = default)
    {
        await repository.AddAsync(product, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateDetailsAsync(
        Guid id,
        ProductSlug slug,
        ProductData data,
        bool isFeatured,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            product =>
            {
                product.ChangeSlug(slug);
                product.UpdateDetails(data);
                product.Feature(isFeatured);
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SubmitAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            product => product.SubmitForApproval(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task PublishAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Variants),
            product => product.Publish(now),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task HideAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            product => product.Hide(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ArchiveAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            product => product.Archive(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RestoreAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            product => product.Restore(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.IncludeAll(),
            product => product.MarkDeleted(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<Guid> AddVariantAsync(
        Guid id,
        VariantData data,
        CancellationToken ct = default)
    {
        var variantId = Guid.Empty;
        await repository.UpdateAsync(
            id,
            query => query.IncludeAll(),
            product => variantId = product.AddVariant(data).Id,
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        return variantId;
    }

    public async Task UpdateVariantAsync(
        Guid id,
        Guid variantId,
        VariantData data,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.IncludeAll(),
            product => product.ChangeVariant(variantId, data),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RemoveVariantAsync(
        Guid id,
        Guid variantId,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.IncludeAll(),
            product => product.RemoveVariant(variantId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetDefaultVariantAsync(
        Guid id,
        Guid variantId,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Variants),
            product => product.SetDefaultVariant(variantId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ReorderVariantsAsync(
        Guid id,
        IReadOnlyList<Guid> variantIds,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Variants),
            product => product.ReorderVariants(variantIds),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetBundleItemsAsync(
        Guid id,
        Guid variantId,
        IReadOnlyList<BundleItemData> items,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.IncludeAll(),
            product => product.SetBundleItems(variantId, items),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetOptionsAsync(
        Guid id,
        IReadOnlyList<OptionData> options,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.IncludeAll(),
            product => product.SetOptions(options),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetSpecificationsAsync(
        Guid id,
        IReadOnlyList<SpecificationData> specifications,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Specifications),
            product => product.SetSpecifications(specifications),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetMediaAsync(
        Guid id,
        IReadOnlyList<MediaData> media,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.IncludeListed(),
            product => product.SetMedia(media),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetCategoriesAsync(
        Guid id,
        IReadOnlyCollection<Guid> categoryIds,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Categories),
            product => product.SetCategories(categoryIds),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetTagsAsync(
        Guid id,
        IReadOnlyCollection<Guid> tagIds,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Tags),
            product => product.SetTags(tagIds),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetCollectionsAsync(
        Guid id,
        IReadOnlyCollection<Guid> collectionIds,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Collections),
            product => product.SetCollections(collectionIds),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetRelationsAsync(
        Guid id,
        IReadOnlyList<RelationData> relations,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Relations),
            product => product.SetRelations(relations),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
