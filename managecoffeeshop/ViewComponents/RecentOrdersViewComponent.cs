using managecoffeeshop.Data;
using Microsoft.AspNetCore.Mvc;

public class RecentOrdersViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _context;

    public RecentOrdersViewComponent(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync(int take = 5)
    {
        var orders = _context.Orders
            .OrderByDescending(o => o.OrderDate)
            .Take(take)
            .ToList();

        return View(orders);
    }
}
