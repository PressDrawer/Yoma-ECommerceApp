using Yoma_ECommerce.Domain.Entities;

namespace Yoma_ECommerce.Application.IRepositories
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Product> AddProductAsync(Product product, CancellationToken cancellationToken = default);
        Task<Product> UpdateProductAsync(Product product, CancellationToken cancellationToken = default);
        Task DeleteProductAsync(Product product, CancellationToken cancellationToken = default);
    }
}
