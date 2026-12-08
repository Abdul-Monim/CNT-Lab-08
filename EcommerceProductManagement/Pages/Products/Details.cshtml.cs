using EcommerceProductManagement.Models;
using EcommerceProductManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProductManagement.Pages.Products;

public class DetailsModel : PageModel
{
    private readonly IProductRepository _productRepository;

    public DetailsModel(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Product Product { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _productRepository.GetByIdAsync(id.Value);
        if (product is null)
        {
            return NotFound();
        }

        Product = product;
        return Page();
    }
}
