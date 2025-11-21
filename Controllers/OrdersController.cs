using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeWebsite.Data;

namespace CoffeeWebsite.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;
        public OrdersController(AppDbContext context) => _context = context;

        public IActionResult MyOrders()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdClaim.Value);

            var orders = _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        [HttpGet]
        public IActionResult DetailsPartial(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null) return NotFound();

            return PartialView("_OrderDetailsPartial", order);
        }

        [HttpGet]
        public IActionResult CancelPartial(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();

            return PartialView("_CancelOrderPartial", order);
        }

        [HttpPost]
        public IActionResult CancelConfirmed(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return Json(new { success = false, message = "Không tìm thấy đơn hàng." });

            if (order.Status == "Hoàn thành")
                return Json(new { success = false, message = "Đơn hàng đã hoàn thành, không thể hủy." });

            order.Status = "Đã hủy";
            _context.SaveChanges();

            return Json(new { success = true });
        }
    }
}
