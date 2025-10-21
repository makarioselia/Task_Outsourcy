using AutoMapper;
using DTOS;
using Models;
using Models.Enum;

namespace Service
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // PRODUCT MAPPING

            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<ProductCreateDto, Product>();

            // CUSTOMER MAPPING

            CreateMap<Customer, CustomerDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ReverseMap();

            CreateMap<CustomerCreateDto, Customer>();

            // ORDER ITEM (OrderProduct) MAPPING

            // Map database entity (OrderProduct) to DTO used for displaying order items
            CreateMap<OrderProduct, OrderItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.PriceAtOrder, opt => opt.MapFrom(src => src.PriceAtOrder));

            // Map DTO used when creating an order item → database entity
            CreateMap<OrderItemCreateDto, OrderProduct>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.PriceAtOrder, opt => opt.Ignore());
            // PriceAtOrder will be calculated later from Product.Price in the service layer

            // ORDER MAPPING

            // Map Order → OrderDto (for simple order listing)
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.ProductIds,
                           opt => opt.MapFrom(src => src.OrderProducts
                               .Select(op => op.ProductId)
                               .ToList()));

            // Map OrderCreateDto → Order (used when creating new orders)
            CreateMap<OrderCreateDto, Order>()
                .ForMember(dest => dest.OrderProducts,
                           opt => opt.MapFrom(src => src.Items))
                // AutoMapper will map each OrderItemCreateDto → OrderProduct
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => OrderStatus.Pending))
                .ForMember(dest => dest.TotalPrice, opt => opt.Ignore());
            // TotalPrice will be calculated after price assignment in the service layer


            // Map Order → OrderDetailsDto (for full order details view)
            CreateMap<Order, OrderDetailsDto>()
                .ForMember(dest => dest.CustomerName,
                           opt => opt.MapFrom(src => src.Customer.FullName))
                .ForMember(dest => dest.NumberOfProducts,
                           opt => opt.MapFrom(src => src.OrderProducts.Sum(op => op.Quantity)))
                .ForMember(dest => dest.Items,
                           opt => opt.MapFrom(src => src.OrderProducts))
                .ForMember(dest => dest.TotalPrice,
                           opt => opt.MapFrom(src => src.TotalPrice));
        }
    }
}
