namespace asp_net_3_2.DTOs.Products;

public sealed record ProductCatalogDto(IReadOnlyList<CatalogItemDto> Items, CatalogPaginationDto Pagination);

public sealed record CatalogItemDto(CatalogProductDto Product, CatalogPricingDto Pricing,
    CatalogAvailabilityDto Availability);

public sealed record CatalogProductDto(int Id, string Name, string Description, string ImagePath,
    CategorySummaryDto Category);

public sealed record CatalogPricingDto(decimal Value);

public sealed record CatalogAvailabilityDto(bool InStock, int Quantity);

public sealed record CatalogPaginationDto(int Page, int PageSize, int TotalCount);
