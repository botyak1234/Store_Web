using Microsoft.AspNetCore.Mvc;
using CustomerService.Application.Interfaces;
using CustomerService.Application.DTOs;
using CustomerService.Application.Requests;

namespace CustomerService.API.Controllers
{
    [ApiController]
    [Route(""api/[controller]"")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost]
        public IActionResult Create(CreateCustomerRequest request)
        {
            // Заглушка
            return Ok();
        }
    }
}
