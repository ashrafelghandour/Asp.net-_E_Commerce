using AutoMapper;
using Application.DTOs;
using Domain.Entities;

namespace API.MappingProfiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product mappings
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, 
                opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
        CreateMap<ProductWithReviewsDto, Product>();
      CreateMap< Product,ProductWithReviewsDto>();

        

        // Category mappings
        CreateMap<Category, CategoryDto>()
            .ForMember(dest => dest.ParentCategoryName, 
                opt => opt.MapFrom(src => src.ParentCategory != null ? src.ParentCategory.Name : null));
        CreateMap<CreateCategoryDto, Category>();

        // Cart mappings
        CreateMap<CartItem, CartItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.Product.ImageUrl))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price))
            .ForMember(dest => dest.SubTotal, opt => opt.MapFrom(src => src.Product.Price * src.Quantity));

        CreateMap<ShoppingCart, CartResponseDto>()
            .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.CartItems.Sum(i => i.Product.Price * i.Quantity)))
            .ForMember(dest => dest.TotalItems, opt => opt.MapFrom(src => src.CartItems.Sum(i => i.Quantity)));

        // Order mappings
        CreateMap<Order, OrderResponseDto>();
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.UnitPrice * src.Quantity));

        CreateMap<CreateOrderDto, Order>();

        // User mappings
        CreateMap<User, UserDto>();
        CreateMap<RegisterRequestDto, User>();
        CreateMap<UpdateUserDto, User>();

        // ProductReview mappings
        CreateMap<ProductReview, ProductReviewDto>();
        CreateMap<ProductReviewDto, ProductReview>();
       CreateMap<ProductReview,ReviewResponseDto>();



    }
}

