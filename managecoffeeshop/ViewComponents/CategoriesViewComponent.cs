using managecoffeeshop.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.ViewComponents
{
    public class CategoriesViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _db;

        public CategoriesViewComponent(ApplicationDbContext _Context)
        {
            _db = _Context;
        }
        public async Task<IViewComponentResult> InvokeAsync() => View(await _db.ProductCategories.ToListAsync());
        
    }
}
