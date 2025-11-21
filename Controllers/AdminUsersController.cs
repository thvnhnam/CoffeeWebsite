using CoffeeWebsite.Data;
using CoffeeWebsite.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace CoffeeWebsite.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : Controller
    {
        private readonly AppDbContext _context;

        public AdminUsersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Users
                .Select(u => new UserWithOrderCountVM
                {
                    User = u,
                    OrderCount = u.Orders.Count(o => o.Status != "Đã hủy")
                })
                .OrderBy(x => x.User.Username)
                .ToList();

            return View(data);
        }

        [HttpPost]
        public IActionResult UpdateRole(int id, string role)
        {
            var user = _context.Users.Find(id);
            if (user == null) return Json(new { success = false, message = "Không tìm thấy người dùng!" });

            user.Role = role;
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult DeletePartial(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return PartialView("_DeleteUserPartial", user);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return Json(new { success = false, message = "Không tìm thấy người dùng!" });

            _context.Users.Remove(user);
            _context.SaveChanges();
            return Json(new { success = true });
        }
    }
}
