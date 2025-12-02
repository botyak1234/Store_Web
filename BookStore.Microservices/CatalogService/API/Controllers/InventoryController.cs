using Microsoft.AspNetCore.Mvc;
using CatalogService.Application.Interfaces;
using CatalogService.Application.DTOs;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _svc;
    public InventoryController(IInventoryService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) => Ok(await _svc.GetByIdAsync(id));

    [HttpPut("adjust/{productId:int}")]
    public async Task<IActionResult> AdjustStock(int productId, [FromQuery] int quantity, [FromQuery] bool increase = true)
    {
        var res = await _svc.UpdateStockAsync(productId, quantity, increase);
        return Ok(res);
    }
}
