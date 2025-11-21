using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeWebsite.Data;
using CoffeeWebsite.Models;
using System.Linq;

namespace CoffeeWebsite.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 9; // số sản phẩm mỗi trang

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? categoryId, string? search, int page = 1)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            // Lọc theo danh mục (nếu có)
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
                ViewBag.SelectedCategoryId = categoryId;
                ViewBag.CategoryName = _context.Categories
                    .FirstOrDefault(c => c.Id == categoryId.Value)?.Name ?? "Tất cả sản phẩm";
            }
            else
            {
                ViewBag.CategoryName = "Tất cả sản phẩm";
            }

            // Tìm kiếm theo tên
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.Contains(search));
                ViewBag.Search = search;
            }

            // Tổng số sản phẩm
            int totalItems = query.Count();

            // Tính tổng số trang
            int totalPages = (int)Math.Ceiling((double)totalItems / PageSize);

            // Giới hạn sản phẩm cho từng trang
            var products = query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            // Truyền thông tin phân trang sang View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(products);
        }

        public IActionResult DetailPartial(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return PartialView("_ProductDetailPartial", product);
        }
    }
}
