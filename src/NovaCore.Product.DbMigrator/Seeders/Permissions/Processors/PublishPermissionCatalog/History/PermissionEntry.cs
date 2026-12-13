namespace NovaCore.Product.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.History;

public sealed record PermissionEntry(
    string Key,
    string Group,
    string[] Providers);
