using EcommerceProductManagement.Models;
using EcommerceProductManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceProductManagement.Pages.Products;

public class IndexModel : PageModel
{
    private readonly IProductRepository _productRepository;

    public IndexModel(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public IReadOnlyList<Product> Products { get; set; } = Array.Empty<Product>();
    public SelectList? Categories { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SelectedCategory { get; set; }

    public async Task OnGetAsync()
    {
        var categories = await _productRepository.GetCategoriesAsync();
        Categories = new SelectList(categories);
        Products = await _productRepository.GetAllAsync(SearchTerm, SelectedCategory);
    }
}
