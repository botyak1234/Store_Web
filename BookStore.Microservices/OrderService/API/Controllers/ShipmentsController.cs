using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Interfaces;
using OrderService.Application.DTOs;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly IShipmentService _svc;
    public ShipmentsController(IShipmentService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) => Ok(await _svc.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ShipmentDto dto) => CreatedAtAction(nameof(Get), new { id = dto.Id }, await _svc.CreateAsync(dto));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ShipmentDto dto) => Ok(await _svc.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => Ok(await _svc.DeleteAsync(id));
}
