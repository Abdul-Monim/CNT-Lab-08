using EcommerceProductManagement.Models;

namespace EcommerceProductManagement.Repositories;

/// <summary>
/// Defines data-access operations for managing products.
/// </summary>
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(string? searchTerm = null, string? category = null);
    Task<IReadOnlyList<string>> GetCategoriesAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<int> AddAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
