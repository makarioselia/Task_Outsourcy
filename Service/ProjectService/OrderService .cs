using AutoMapper;
using DTOS;
using Models;
using Models.Enum;
using Repository;

namespace Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ICustomerRepository _customerRepo;
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orderRepo,
            ICustomerRepository customerRepo,
            IProductRepository productRepo,
            IMapper mapper)
        {
            _orderRepo = orderRepo;
            _customerRepo = customerRepo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        // Create Order
        public async Task<ApiResponse<OrderDetailsDto>> CreateOrderAsync(OrderCreateDto dto)
        {
            if (dto.CustomerId <= 0)
                return ApiResponse<OrderDetailsDto>.ValidationError("CustomerId is required.");

            if (dto.Items == null || !dto.Items.Any())
                return ApiResponse<OrderDetailsDto>.ValidationError("Order must contain at least one product.");

            // Check Customer Exists
            var customer = await _customerRepo.GetByIdAsync(dto.CustomerId);
            if (customer == null)
                return ApiResponse<OrderDetailsDto>.NotFound("Customer not found.");

            // Fetch Products by IDs
            var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _productRepo.GetByIdsAsync(productIds);

            if (products.Count() != productIds.Count)
                return ApiResponse<OrderDetailsDto>.BadRequest("One or more product IDs are invalid.");

            // Build OrderProducts and Calculate Total
            var orderProducts = new List<OrderProduct>();
            double totalPrice = 0;

            foreach (var item in dto.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);

                if (item.Quantity <= 0)
                    return ApiResponse<OrderDetailsDto>.ValidationError($"Invalid quantity for product {product.Id}.");

                var priceAtOrder = product.Price;
                totalPrice += priceAtOrder * item.Quantity;

                orderProducts.Add(new OrderProduct
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    PriceAtOrder = priceAtOrder
                });
            }

            // Map and Create Order
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                TotalPrice = totalPrice,
                OrderProducts = orderProducts
            };

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveAsync();

            var result = _mapper.Map<OrderDetailsDto>(order);
            result.CustomerName = customer.FullName;

            return ApiResponse<OrderDetailsDto>.Created(result, "Order created successfully.");
        }

        // Get Order by Id
        public async Task<ApiResponse<OrderDetailsDto>> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null)
                return ApiResponse<OrderDetailsDto>.NotFound("Order not found.");

            var dto = _mapper.Map<OrderDetailsDto>(order);
            return ApiResponse<OrderDetailsDto>.Ok(dto, "Order retrieved successfully.");
        }

        // Update Order Status
        public async Task<ApiResponse<string>> UpdateOrderStatusAsync(int id, string newStatus)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null)
                return ApiResponse<string>.NotFound("Order not found.");

            if (!Enum.TryParse<OrderStatus>(newStatus, true, out var parsedStatus))
                return ApiResponse<string>.ValidationError("Invalid order status.");

            // If same status, no update needed
            if (order.Status == parsedStatus)
                return ApiResponse<string>.Ok($"Order already in status {parsedStatus}");

            // If Delivered -> reduce stock
            if (parsedStatus == OrderStatus.Delivered)
            {
                foreach (var op in order.OrderProducts)
                {
                    var product = await _productRepo.GetByIdAsync(op.ProductId);

                    if (product == null)
                        return ApiResponse<string>.NotFound($"Product {op.ProductId} not found.");

                    if (product.Stock < op.Quantity)
                        return ApiResponse<string>.Conflict($"Product {product.Name} stock insufficient.");

                    product.Stock -= op.Quantity;
                    _productRepo.Update(product);
                }
            }

            order.Status = parsedStatus;
            _orderRepo.Update(order);

            await _productRepo.SaveAsync();
            await _orderRepo.SaveAsync();

            return ApiResponse<string>.Ok($"Order {id} status updated to {parsedStatus}");
        }
    }
}
