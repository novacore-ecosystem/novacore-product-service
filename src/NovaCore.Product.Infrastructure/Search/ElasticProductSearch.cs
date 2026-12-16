using System.Collections.Concurrent;

using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Analysis;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.Mapping;
using Elastic.Clients.Elasticsearch.QueryDsl;

using NovaCore.BuildingBlock.Application.Abstractions.Common;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.Search.Abstractions;
using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Abstractions.Search;
using NovaCore.Product.Domain.Catalog;
using NovaCore.Product.Domain.Products;

namespace NovaCore.Product.Infrastructure.Search;

/// <summary>
/// Searches text in Elasticsearch, one index per tenant; lists without text come from the database
/// </summary>
public sealed class ElasticProductSearch(
    ElasticsearchClient client,
    IElasticsearchIndexer<ProductSearchDocument> indexer,
    IProductReadService productReadService,
    ICatalogStore catalogStore,
    ICurrentTenant currentTenant,
    IOptions<SearchSettings> settings) : IProductSearch, IProductSearchIndex
{
    private const string _analyzer = "folding";
    private const int _batchSize = 200;
    private static readonly ConcurrentDictionary<string, bool> _readyIndexes = new();

    public async Task<PaginatedResult<ProductItem>> SearchAsync(
        ProductFilter filter,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(filter.Text))
            return await productReadService.SearchAsync(filter, ct);

        var index = await EnsureIndexAsync(ct);
        var filters = await ToFiltersAsync(filter, ct);
        var pageNumber = Math.Max(filter.Page, 1);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        var text = filter.Text;

        var response = await client.SearchAsync<ProductSearchDocument>(
            search => search
                .Indices(index)
                .From((pageNumber - 1) * pageSize)
                .Size(pageSize)
                .Query(query => query.Bool(boolean => boolean
                    .Must(must => must.MultiMatch(match => match
                        .Fields(
                            new[] {
                                "name^4",
                                "translated^3",
                                "skus^3",
                                "summary^2",
                                "description",
                            })
                        .Query(text)))
                    .Filter(filters))),
            ct);
        if (!response.IsValidResponse)
            throw new InvalidOperationException($"Elasticsearch search failed: {response.DebugInformation}");

        var ids = response.Documents
            .Select(x => Guid.Parse(x.Id))
            .ToList();
        var products = await productReadService.ListByIdsAsync(ids, ct);

        return PaginatedResult<ProductItem>.Create(
            products,
            pageNumber,
            pageSize,
            (int)response.Total);
    }

    public async Task SyncAsync(
        Guid productId,
        CancellationToken ct = default)
    {
        var index = await EnsureIndexAsync(ct);
        var product = await productReadService.FindAsync(productId, ct);
        if (product is null)
        {
            await indexer.DeleteAsync(
                index,
                productId.ToString(),
                ct);
            return;
        }

        var document = ProductSearchDocument.From(product);
        await indexer.IndexAsync(
            index,
            document.Id,
            document,
            ct);
    }

    public async Task<int> RebuildAsync(CancellationToken ct = default)
    {
        var index = ToIndexName();
        await indexer.RecreateIndexAsync(
            index,
            Map,
            Configure,
            ct);
        _readyIndexes[index] = true;

        var written = 0;
        Guid? afterId = null;
        while (true)
        {
            var ids = await productReadService.ListIdsAsync(
                afterId,
                _batchSize,
                ct);
            if (ids.Count == 0) return written;

            var products = await productReadService.ListByIdsAsync(ids, ct);
            var documents = new List<(string Id, ProductSearchDocument Document)>();
            foreach (var product in products)
            {
                var detailed = await productReadService.FindAsync(
                    product.Id,
                    ct);
                if (detailed is null) continue;

                var document = ProductSearchDocument.From(detailed);
                documents.Add((document.Id, document));
            }

            await indexer.BulkIndexAsync(
                index,
                documents,
                ct);
            written += documents.Count;
            afterId = ids[^1];
        }
    }

    /// <summary>
    /// Creates the index of the current tenant once per process
    /// </summary>
    /// <returns>The index name</returns>
    private async Task<string> EnsureIndexAsync(CancellationToken ct)
    {
        var index = ToIndexName();
        if (_readyIndexes.ContainsKey(index)) return index;

        await indexer.EnsureIndexAsync(
            index,
            Map,
            Configure,
            ct);
        _readyIndexes[index] = true;

        return index;
    }

    /// <summary>
    /// Turns the filter into exact conditions
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>A collection of conditions</returns>
    private async Task<Action<QueryDescriptor<ProductSearchDocument>>[]> ToFiltersAsync(
        ProductFilter filter,
        CancellationToken ct)
    {
        var conditions = new List<Action<QueryDescriptor<ProductSearchDocument>>>();
        AddTerm(
            conditions,
            "kind",
            filter.Kind?.ToString());
        AddTerm(
            conditions,
            "status",
            filter.Status?.ToString());
        AddTerm(
            conditions,
            "brandId",
            filter.BrandId?.ToString());
        AddTerm(
            conditions,
            "tagIds",
            filter.TagId?.ToString());
        AddTerm(
            conditions,
            "collectionIds",
            filter.CollectionId?.ToString());

        if (filter.IsFeatured is not null)
        {
            var isFeatured = filter.IsFeatured.Value;
            conditions.Add(query => query.Term(term => term
                .Field("isFeatured")
                .Value(isFeatured)));
        }

        if (filter.CategoryId is not null)
        {
            var categories = await catalogStore.ListAsync<Category>(ct);
            var values = WithDescendants(filter.CategoryId.Value, categories)
                .Select(x => FieldValue.String(x.ToString()))
                .ToArray();
            var terms = new TermsQueryField(values);
            conditions.Add(query => query.Terms(term => term
                .Field("categoryIds")
                .Terms(terms)));
        }

        return [.. conditions];
    }

    /// <summary>
    /// Name of the index of the current tenant
    /// </summary>
    /// <returns>The name</returns>
    private string ToIndexName() => $"{settings.Value.IndexPrefix}-{currentTenant.Id?.ToString("N") ?? "host"}";

    /// <summary>
    /// Adds an exact filter when there is a value
    /// </summary>
    /// <param name="conditions">Conditions</param>
    /// <param name="field">Field</param>
    /// <param name="value">Value</param>
    private static void AddTerm(
        List<Action<QueryDescriptor<ProductSearchDocument>>> conditions,
        string field,
        string? value)
    {
        if (value is not null)
            conditions.Add(query => query.Term(term => term
                .Field(field)
                .Value(value)));
    }

    /// <summary>
    /// Widens a category to everything below it
    /// </summary>
    /// <param name="categoryId">Category id</param>
    /// <param name="categories">Categories</param>
    /// <returns>A collection of ids</returns>
    private static List<Guid> WithDescendants(
        Guid categoryId,
        IReadOnlyList<Category> categories)
    {
        var children = categories.ToLookup(x => x.ParentId, x => x.Id);

        List<Guid> ids = [categoryId];
        for (var i = 0; i < ids.Count; i++)
        {
            var below = children[ids[i]]
                .Where(x => !ids.Contains(x))
                .ToList();
            ids.AddRange(below);
        }

        return ids;
    }

    /// <summary>
    /// Declares how the fields are searched
    /// </summary>
    /// <param name="properties">Properties</param>
    private static void Map(
        PropertiesDescriptor<ProductSearchDocument> properties)
    {
        properties
            .Keyword(x => x.Id)
            .Text(x => x.Name, text => text.Analyzer(_analyzer))
            .Text(x => x.Summary, text => text.Analyzer(_analyzer))
            .Text(x => x.Description, text => text.Analyzer(_analyzer))
            .Text(x => x.Translated, text => text.Analyzer(_analyzer))
            .Text(x => x.Skus)
            .Keyword(x => x.Kind)
            .Keyword(x => x.Status)
            .Keyword(x => x.BrandId!)
            .Keyword(x => x.CategoryIds)
            .Keyword(x => x.TagIds)
            .Keyword(x => x.CollectionIds)
            .Boolean(x => x.IsFeatured)
            .IntegerNumber(x => x.SortOrder);
    }

    /// <summary>
    /// Lets words match with or without their accents
    /// </summary>
    /// <param name="index">Index settings</param>
    private static void Configure(
        IndexSettingsDescriptor<ProductSearchDocument> index)
    {
        index.Analysis(analysis => analysis
            .TokenFilters(filters => filters
                .AsciiFolding("fold", fold => fold.PreserveOriginal(true)))
            .Analyzers(analyzers => analyzers
                .Custom(
                    _analyzer,
                    custom => custom
                        .Tokenizer("standard")
                        .Filter(["lowercase", "fold"]))));
    }
}
