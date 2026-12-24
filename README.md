# novacore-product-service

The NovaCore catalog: goods, services and digital items with variants and bundles, brands, categories, tags, collections, options, specifications, warranties, media and a storefront.

## Place in NovaCore
**Serves:** `nova-wcm` (basic catalog for display), `nova-oms` (products for sale), storefront and embedded product-list widgets.
**Does not own:** stock quantities (inventory service), media files (storage service), orders.
**Used by:** `nova-wcm`, `nova-oms`, the inventory service, customer sites through the delivery API.

Stock is not kept here. Each variant says whether its stock is counted; the inventory service counts it.

## Run locally

Needs the .NET 10 SDK, PostgreSQL, MongoDB and Kafka, and access to the `github-nova` package feed.

```bash
dotnet run --project src/NovaCore.Product.DbMigrator
dotnet run --project src/NovaCore.Product.API
dotnet test
```

Optional features, both off by default:

| Setting | Effect when on |
|---|---|
| `Inventory:Enabled` | Stock numbers come from the inventory service over gRPC |
| `Search:Enabled` | Storefront search uses Elasticsearch instead of the database |

Multi-tenancy is off by default: everything lives in the host database.

## Routes

| Route | Use |
|---|---|
| `/public/products`, `/public/categories` | Storefront, no sign-in |
| `/products` | Products, variants, bundles and publishing |
| `/catalog` | Brands, categories, tags, collections, options, specifications, warranties |
| `/deadletters` | Events that kept failing |

## Migrations

```bash
dotnet ef migrations add <Name> \
  --project src/NovaCore.Product.Persistence \
  --startup-project src/NovaCore.Product.Persistence
```

## Deploy

See [deploy/k8s/README.md](deploy/k8s/README.md).

## Tasks
Open and done work is tracked in `Tasks/README.md`.
