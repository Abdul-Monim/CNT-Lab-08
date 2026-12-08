using EcommerceProductManagement.Models;
using EcommerceProductManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProductManagement.Pages.Products;

public class CreateModel : PageModel
{
    private readonly IProductRepository _productRepository;

    public CreateModel(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _productRepository.AddAsync(Product);
        TempData["StatusMessage"] = $"Product \"{Product.Name.Trim()}\" was added.";
        return RedirectToPage("Index");
    }
}
