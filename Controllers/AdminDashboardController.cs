using CoffeeWebsite.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CoffeeWebsite.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly AppDbContext _context;

        public AdminDashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(DateTime? start, DateTime? end)
        {
            start ??= DateTime.Now.AddDays(-14);
            end ??= DateTime.Now;

            var orders = _context.Orders
                .Where(o => o.OrderDate.Date >= start.Value.Date && o.OrderDate.Date <= end.Value.Date)
                .ToList();

            ViewBag.TotalOrders = orders.Count;
            ViewBag.Processing = orders.Count(o => o.Status == "Đang xử lý");
            ViewBag.Shipping = orders.Count(o => o.Status == "Đang giao");
            ViewBag.Completed = orders.Count(o => o.Status == "Hoàn thành");
            ViewBag.Cancelled = orders.Count(o => o.Status == "Đã hủy");

            ViewBag.TotalRevenue = orders.Where(o => o.Status != "Đã hủy")
                             .Sum(o => o.TotalAmount);
            ViewBag.TodayRevenue = orders
                .Where(o => o.OrderDate.Date == DateTime.Today && o.Status != "Đã hủy")
                .Sum(o => o.TotalAmount);

            var revenueByDate = orders
                .Where(o => o.Status != "Đã hủy")
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new {
                    Date = g.Key.ToString("dd/MM"),
                    Revenue = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(x => x.Date)
                .ToList();

            return View(revenueByDate);
        }
    }
}
