using EcommerceProductManagement.Models;
using EcommerceProductManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProductManagement.Pages.Products;

public class EditModel : PageModel
{
    private readonly IProductRepository _productRepository;

    public EditModel(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var updated = await _productRepository.UpdateAsync(Product);
        if (!updated)
        {
            return NotFound();
        }

        TempData["StatusMessage"] = $"Product \"{Product.Name.Trim()}\" was updated.";
        return RedirectToPage("Index");
    }
}
