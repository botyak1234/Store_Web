using Microsoft.AspNetCore.Mvc;
using CustomerService.Application.Interfaces;
using CustomerService.Application.Requests;

namespace CustomerService.API.Controllers
{
    [ApiController]
    [Route(""api/[controller]"")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _svc;

        public CustomersController(ICustomerService svc) => _svc = svc;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _svc.ListAsync());

        [HttpGet(""{id:guid}"")]
        public async Task<IActionResult> Get(Guid id)
        {
            var c = await _svc.GetByIdAsync(id);
            return c == null ? NotFound() : Ok(c);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request)
        {
            var res = await _svc.CreateAsync(request);
            return CreatedAtAction(nameof(Get), new { id = res.Id }, res);
        }

        [HttpPut(""{id:guid}"")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerRequest request)
        {
            if (id != request.Id) return BadRequest();
            await _svc.UpdateAsync(request);
            return NoContent();
        }

        [HttpDelete(""{id:guid}"")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _svc.DeleteAsync(id);
            return NoContent();
        }
    }
}
