using ECommerce.Api.DTOs;
using ECommerce.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InventoryItemResponse>>> GetAll(CancellationToken ct)
    {
        var items = await inventoryService.GetAllInventoryAsync(ct);
        return Ok(items);
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<IReadOnlyList<InventoryItemResponse>>> GetLowStock(CancellationToken ct)
    {
        var items = await inventoryService.GetLowStockAsync(ct);
        return Ok(items);
    }

    [HttpGet("out-of-stock")]
    public async Task<ActionResult<IReadOnlyList<InventoryItemResponse>>> GetOutOfStock(CancellationToken ct)
    {
        var items = await inventoryService.GetOutOfStockAsync(ct);
        return Ok(items);
    }

    [HttpPatch("products/{productId:int}/adjust")]
    public async Task<ActionResult<InventoryItemResponse>> AdjustStock(
        int productId,
        [FromBody] AdjustStockRequest request,
        CancellationToken ct)
    {
        try
        {
            var updated = await inventoryService.AdjustStockAsync(productId, request, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("products/{productId:int}/stock")]
    public async Task<ActionResult<InventoryItemResponse>> SetStock(
        int productId,
        [FromBody] SetStockRequest request,
        CancellationToken ct)
    {
        try
        {
            var updated = await inventoryService.SetStockAsync(productId, request, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}