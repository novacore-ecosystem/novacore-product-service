using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.API.Endpoints.Catalog;

internal static class CatalogKindRoute
{
    /// <summary>
    /// Reads the kind named in an address, whatever its casing.
    /// </summary>
    /// <param name="kind">Text of the address</param>
    /// <returns>The kind</returns>
    internal static CatalogKind Read(string kind)
    {
        var isKnown = Enum.TryParse<CatalogKind>(
            kind,
            ignoreCase: true,
            out var parsed);
        if (!isKnown || !Enum.IsDefined(parsed))
            throw new NotFoundException($"There is no catalog of '{kind}'.");

        return parsed;
    }
}
