using Microsoft.AspNetCore.Mvc;
using CatalogService.Application.Interfaces;
using CatalogService.Application.DTOs;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _svc;
    public ReviewsController(IReviewService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) => Ok(await _svc.GetByIdAsync(id));

    [HttpGet("by-product/{productId:int}")]
    public async Task<IActionResult> GetByProduct(int productId) => Ok(await _svc.GetByProductIdAsync(productId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ReviewDto dto) => CreatedAtAction(nameof(Get), new { id = dto.Id }, await _svc.CreateAsync(dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => Ok(await _svc.DeleteAsync(id));
}
