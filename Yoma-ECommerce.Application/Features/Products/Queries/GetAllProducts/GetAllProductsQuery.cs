using MediatR;
using Yoma_ECommerce.Application.DTOs.Products;

namespace Yoma_ECommerce.Application.Features.Products.Queries.GetAllProducts
{
    public record GetAllProductsQuery : IRequest<IReadOnlyList<ProductDto>>;
}
