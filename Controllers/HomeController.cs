using Microsoft.AspNetCore.Mvc;
using CoffeeWebsite.Data;
using System.Linq;

namespace CoffeeWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Lấy danh sách sản phẩm theo từng danh mục
            var coffeeProducts = _context.Products.Where(p => p.CategoryId == 1).ToList();
            var teaProducts = _context.Products.Where(p => p.CategoryId == 2).ToList();
            var cakeProducts = _context.Products.Where(p => p.CategoryId == 3).ToList();

            // Truyền nhiều loại sản phẩm qua ViewBag (hoặc ViewModel tùy bạn)
            ViewBag.Coffee = coffeeProducts;
            ViewBag.Tea = teaProducts;
            ViewBag.Cake = cakeProducts;

            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
