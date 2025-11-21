using Microsoft.AspNetCore.Mvc;
using CoffeeWebsite.Data;

namespace CoffeeWebsite.ViewComponents
{
    public class MenuCategoryViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;
        public MenuCategoryViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(int categoryId, string categoryName, string color)
        {
            var products = _context.Products.Where(p => p.CategoryId == categoryId).ToList();
            ViewBag.CategoryName = categoryName;
            ViewBag.Color = color;
            return View(products);
        }
    }
}
