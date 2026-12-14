using MediatR;
using Yoma_ECommerce.Application.DTOs.Products;
using Yoma_ECommerce.Application.IRepositories;
using Yoma_ECommerce.Domain.Entities;

namespace Yoma_ECommerce.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
    {
        private readonly IProductRepository _productRepository;

        public CreateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                throw new ArgumentException("Product name is required.", nameof(request.Name));
            }

            if (request.Price < 0)
            {
                throw new ArgumentException("Product price cannot be negative.", nameof(request.Price));
            }

            if (request.StockQuantity < 0)
            {
                throw new ArgumentException("Stock quantity cannot be negative.", nameof(request.StockQuantity));
            }

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Description = request.Description?.Trim() ?? string.Empty,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _productRepository.AddProductAsync(product, cancellationToken);
            return created.ToDto();
        }
    }
}
