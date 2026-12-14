using MediatR;
using Yoma_ECommerce.Application.DTOs.Products;
using Yoma_ECommerce.Application.IRepositories;

namespace Yoma_ECommerce.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
    {
        private readonly IProductRepository _productRepository;

        public UpdateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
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

            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"Product '{request.Id}' was not found.");

            product.Name = request.Name.Trim();
            product.Description = request.Description?.Trim() ?? string.Empty;
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;

            var updated = await _productRepository.UpdateProductAsync(product, cancellationToken);
            return updated.ToDto();
        }
    }
}
