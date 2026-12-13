namespace NovaCore.Product.Infrastructure.Search;

public sealed class SearchSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Search";

    /// <summary>Whether text search uses Elasticsearch; off searches the database.</summary>
    public bool Enabled { get; set; }
    /// <summary>Elasticsearch node address.</summary>
    public string Url { get; set; } = string.Empty;
    /// <summary>Basic auth user.</summary>
    public string Username { get; set; } = string.Empty;
    /// <summary>Basic auth password.</summary>
    public string Password { get; set; } = string.Empty;
    /// <summary>Start of the index names.</summary>
    public string IndexPrefix { get; set; } = "products";
}
