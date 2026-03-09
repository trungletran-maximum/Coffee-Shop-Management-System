using managecoffeeshop.Data;
using managecoffeeshop.Models.EF;
using managecoffeeshop.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

public class ProductMenuViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _context;

    public ProductMenuViewComponent(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync(int? orderId)
    {
        var productcategories = await _context.ProductCategories.ToListAsync();
        var products = await _context.Products.ToListAsync();



        var model = new ProductMenuVM
        {
            ProductCategories = productcategories,
            Products = products,
            OrderId = orderId
        };

        return View(model);
    }
}
