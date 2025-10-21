using DTOS;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // 🟢 POST /api/orders
        // Create a new order
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderCreateDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<string>.BadRequest("Request body cannot be null."));

            var response = await _orderService.CreateOrderAsync(dto);

            // Return status code from ApiResponse directly
            return StatusCode(response.StatusCode, response);
        }

        // GET /api/orders/{id}
        // Get details of a specific order
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var response = await _orderService.GetOrderByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        // POST /api/orders/update-status/{id}?status=Delivered
        // Update order status (e.g. Delivered)
        [HttpPost("update-status/{id:int}")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromQuery] string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return BadRequest(ApiResponse<string>.BadRequest("Status query parameter is required."));

            var response = await _orderService.UpdateOrderStatusAsync(id, status);
            return StatusCode(response.StatusCode, response);
        }
    }
}
