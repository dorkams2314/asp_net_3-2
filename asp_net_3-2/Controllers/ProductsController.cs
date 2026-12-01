using System.ComponentModel.DataAnnotations;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using asp_net_3_2.Security;
using asp_net_3_2.DTOs.Products;
using asp_net_3_2.Services;
using Microsoft.AspNetCore.Mvc;

namespace asp_net_3_2.Controllers;

[Authorize(Policy = Policies.Admin)]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/products")]
public sealed class ProductsController(IService<ProductDto, ProductWriteDto, ProductWriteDto, PatchProductDto> service)
    : CrudController<ProductDto, ProductWriteDto, ProductWriteDto, PatchProductDto>(service)
{
    [MapToApiVersion("1.0")]
    public override Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(
        [Range(1, int.MaxValue / 100)] int page = 1, [Range(1, 100)] int pageSize = 10,
        CancellationToken cancellationToken = default) =>
        base.GetAll(page, pageSize, cancellationToken);

    [HttpGet]
    [MapToApiVersion("2.0")]
    [ProducesResponseType<ProductCatalogDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductCatalogDto>> GetCatalog(
        [Range(1, int.MaxValue / 100)] int page = 1, [Range(1, 100)] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await GetPageAsync(page, pageSize, cancellationToken);
        var items = result.Items.Select(item => new CatalogItemDto(
            new CatalogProductDto(item.Id, item.Name, item.Description, item.ImagePath, item.Category),
            new CatalogPricingDto(item.Price),
            new CatalogAvailabilityDto(item.StockQuantity > 0, item.StockQuantity))).ToList();
        return Ok(new ProductCatalogDto(items, new CatalogPaginationDto(page, pageSize, result.TotalCount)));
    }

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<ActionResult<ProductDto>> GetById(int id, CancellationToken cancellationToken) =>
        base.GetById(id, cancellationToken);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<ActionResult<ProductDto>> Create(ProductWriteDto dto, CancellationToken cancellationToken) =>
        base.Create(dto, cancellationToken);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<IActionResult> Update(int id, ProductWriteDto dto, CancellationToken cancellationToken) =>
        base.Update(id, dto, cancellationToken);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<IActionResult> Patch(int id, PatchProductDto dto, CancellationToken cancellationToken) =>
        base.Patch(id, dto, cancellationToken);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        base.Delete(id, cancellationToken);
}
