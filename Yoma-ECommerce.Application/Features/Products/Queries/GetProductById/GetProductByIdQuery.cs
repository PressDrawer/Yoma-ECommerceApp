using MediatR;
using Yoma_ECommerce.Application.DTOs.Products;

namespace Yoma_ECommerce.Application.Features.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
}
