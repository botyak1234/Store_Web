using AutoMapper;
using CatalogService.Domain.Entities;
using CatalogService.Application.DTOs;
using CatalogService.Application.Requests;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryRequest, Category>();
        CreateMap<UpdateCategoryRequest, Category>();

        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.InventoryQuantity, opt => opt.MapFrom(src => src.Inventory != null ? src.Inventory.Quantity : (int?)null));
        CreateMap<CreateProductRequest, Product>();
        CreateMap<UpdateProductRequest, Product>();

        CreateMap<Customer, CustomerDto>()
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address?.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address?.City))
            .ForMember(d => d.State, o => o.MapFrom(s => s.Address?.State))
            .ForMember(d => d.ZipCode, o => o.MapFrom(s => s.Address?.ZipCode))
            .ForMember(d => d.Country, o => o.MapFrom(s => s.Address?.Country));
        CreateMap<CreateCustomerRequest, Customer>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new BookStore.Domain.ValueObjects.Address(
                src.Street ?? string.Empty,
                src.City ?? string.Empty,
                src.State ?? string.Empty,
                src.ZipCode ?? string.Empty,
                src.Country ?? string.Empty)));

        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.UnitPrice));
        
        CreateMap<Payment, PaymentDto>().ReverseMap();
        CreateMap<Shipment, ShipmentDto>().ReverseMap();
        CreateMap<Inventory, InventoryDto>().ReverseMap();
        CreateMap<Review, ReviewDto>().ReverseMap();
    }
}
