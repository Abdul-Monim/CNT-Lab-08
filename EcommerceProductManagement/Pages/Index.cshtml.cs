using EcommerceProductManagement.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProductManagement.Pages;

public class IndexModel : PageModel
{
    private readonly IProductRepository _productRepository;

    public IndexModel(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public int TotalProducts { get; set; }
    public int TotalStock { get; set; }
    public decimal AveragePrice { get; set; }
    public int LowStockCount { get; set; }

    public async Task OnGetAsync()
    {
        var products = await _productRepository.GetAllAsync();
        TotalProducts = products.Count;
        if (TotalProducts > 0)
        {
            TotalStock = products.Sum(p => p.Stock);
            AveragePrice = products.Average(p => p.Price);
            LowStockCount = products.Count(p => p.Stock <= 5);
        }
    }
}
