using DTOS;

namespace Service
{
    public interface IOrderService
    {
        Task<ApiResponse<OrderDetailsDto>> CreateOrderAsync(OrderCreateDto dto);
        Task<ApiResponse<OrderDetailsDto>> GetOrderByIdAsync(int id);
        Task<ApiResponse<string>> UpdateOrderStatusAsync(int id, string newStatus);
    }
}
