using DTOS;
using Microsoft.AspNetCore.Mvc;
using Service;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    // GET /customers
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllCustomersAsync();
        return Ok(ApiResponse<IEnumerable<CustomerDto>>.Ok(result, "Customers retrieved successfully"));
    }

    // GET /customers/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetCustomerByIdAsync(id);
        if (result == null)
            return NotFound(ApiResponse<string>.NotFound("Customer not found"));

        return Ok(ApiResponse<CustomerDto>.Ok(result, "Customer retrieved successfully"));
    }

    // POST /customers
    [HttpPost]
    public async Task<IActionResult> Create(CustomerCreateDto dto)
    {
        var result = await _service.CreateCustomerAsync(dto);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<CustomerDto>.Created(result, "Customer created successfully")
        );
    }
}
