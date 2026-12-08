using EcommerceProductManagement.Models;
using EcommerceProductManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProductManagement.Pages.Products;

public class DeleteModel : PageModel
{
    private readonly IProductRepository _productRepository;

    public DeleteModel(IProductRepository productRepository)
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var existing = await _productRepository.GetByIdAsync(id.Value);
        if (existing is null)
        {
            return NotFound();
        }

        await _productRepository.DeleteAsync(id.Value);
        TempData["StatusMessage"] = $"Product \"{existing.Name}\" was deleted.";
        return RedirectToPage("Index");
    }
}
