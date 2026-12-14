using Yoma_ECommerce.Domain.Entities;

namespace Yoma_ECommerce.Application.DTOs.Products
{
    public static class ProductMappings
    {
        public static ProductDto ToDto(this Product product) =>
            new(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.StockQuantity,
                product.CreatedAt);
    }
}
