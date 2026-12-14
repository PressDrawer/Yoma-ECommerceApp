using MediatR;
using Yoma_ECommerce.Application.DTOs.Products;

namespace Yoma_ECommerce.Application.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        int StockQuantity) : IRequest<ProductDto>;
}
