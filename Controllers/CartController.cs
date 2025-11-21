using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeWebsite.Data;
using CoffeeWebsite.Models;

namespace CoffeeWebsite.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId()
        {
            var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (idClaim != null)
                return int.Parse(idClaim.Value);

            return 0;
        }

        private string GetCartKey()
        {
            return $"cart_guest";
        }

        private List<CartItem> GetSessionCart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(GetCartKey());
            if (cart == null)
            {
                cart = new List<CartItem>();
                HttpContext.Session.SetObjectAsJson(GetCartKey(), cart);
            }
            return cart;
        }

        private void SaveSessionCart(List<CartItem> cart)
        {
            HttpContext.Session.SetObjectAsJson(GetCartKey(), cart);
        }

        // ----------------- HIỂN THỊ GIỎ HÀNG -----------------
        public IActionResult Index()
        {
            int userId = GetUserId();
            List<CartItem> cartItems;

            if (userId > 0)
            {
                // Giỏ hàng lưu trong DB
                cartItems = _context.UserCarts
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .Select(c => new CartItem
                    {
                        Product = c.Product,
                        Quantity = c.Quantity
                    })
                    .ToList();
            }
            else
            {
                // Giỏ hàng khách (session)
                cartItems = GetSessionCart();
            }

            return View(cartItems);
        }

        [HttpPost]
        public IActionResult Add(int id, int quantity)
        {
            if (quantity <= 0) quantity = 1;

            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            int userId = GetUserId();

            // Nếu chưa đăng nhập → yêu cầu login
            if (userId == 0)
            {
                TempData["Error"] = "Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng.";
                return RedirectToAction("Login", "Account");
            }

            // Giỏ hàng của user trong DB
            var cartItem = _context.UserCarts
                .FirstOrDefault(c => c.UserId == userId && c.ProductId == id);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                _context.UserCarts.Add(new UserCart
                {
                    UserId = userId,
                    ProductId = id,
                    Quantity = quantity
                });
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            int userId = GetUserId();

            if (userId > 0)
            {
                var cartItem = _context.UserCarts
                    .FirstOrDefault(c => c.UserId == userId && c.ProductId == id);
                if (cartItem != null)
                {
                    cartItem.Quantity = quantity > 0 ? quantity : 1;
                    _context.SaveChanges();
                }
            }
            else
            {
                var cart = GetSessionCart();
                var item = cart.FirstOrDefault(p => p.Product.Id == id);
                if (item != null)
                {
                    item.Quantity = quantity > 0 ? quantity : 1;
                    SaveSessionCart(cart);
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            int userId = GetUserId();

            if (userId > 0)
            {
                var item = _context.UserCarts
                    .FirstOrDefault(c => c.UserId == userId && c.ProductId == id);
                if (item != null)
                {
                    _context.UserCarts.Remove(item);
                    _context.SaveChanges();
                }
            }
            else
            {
                var cart = GetSessionCart();
                var item = cart.FirstOrDefault(p => p.Product.Id == id);
                if (item != null)
                {
                    cart.Remove(item);
                    SaveSessionCart(cart);
                }
            }

            return RedirectToAction("Index");
        }

       public IActionResult Checkout()
        {
            int userId = GetUserId();
            List<CartItem> cart;
            User? user = null;

            if (userId > 0)
            {
                user = _context.Users.Find(userId);
                cart = _context.UserCarts
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .Select(c => new CartItem
                    {
                        Product = c.Product,
                        Quantity = c.Quantity
                    })
                    .ToList();
            }
            else
            {
                cart = GetSessionCart();
            }

            if (!cart.Any())
                return RedirectToAction("Index");

            ViewBag.User = user;
            ViewBag.DiscountPercent = HttpContext.Session.GetInt32("DiscountPercent") ?? 0;

            return View(cart);
        }


       [HttpPost]
        public IActionResult PlaceOrder(string CustomerName, string Phone, string Address)
        {
            int userId = GetUserId();
            List<CartItem> cart;

            if (userId > 0)
            {
                cart = _context.UserCarts
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .Select(c => new CartItem
                    {
                        Product = c.Product,
                        Quantity = c.Quantity
                    })
                    .ToList();
            }
            else
            {
                cart = GetSessionCart();
            }

            if (!cart.Any())
                return RedirectToAction("Index");

            // --- Cập nhật thông tin user nếu trống ---
            if (userId > 0)
            {
                var user = _context.Users.Find(userId);
                if (user != null)
                {
                    bool updated = false;

                    if (string.IsNullOrEmpty(user.FullName))
                    {
                        user.FullName = CustomerName;
                        updated = true;
                    }

                    if (string.IsNullOrEmpty(user.Phone))
                    {
                        user.Phone = Phone;
                        updated = true;
                    }

                    if (string.IsNullOrEmpty(user.Address))
                    {
                        user.Address = Address;
                        updated = true;
                    }

                    if (updated)
                    {
                        _context.Users.Update(user);
                        _context.SaveChanges();
                    }
                }
            }

            // ---- Tính tổng sau giảm ---
            decimal subtotal = cart.Sum(x => x.Product.Price * x.Quantity);

            int discountPercent = HttpContext.Session.GetInt32("DiscountPercent") ?? 0;

            decimal discount = subtotal * discountPercent / 100;
            decimal totalAmount = subtotal - discount;

            var order = new Order
            {
                UserId = userId,
                CustomerName = CustomerName,
                Phone = Phone,
                Address = Address,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                Status = "Đang xử lý"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cart)
            {
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.Product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                });
            }

            _context.SaveChanges();

            // Xóa giỏ hàng
            if (userId > 0)
            {
                var userCart = _context.UserCarts.Where(c => c.UserId == userId);
                _context.UserCarts.RemoveRange(userCart);
                _context.SaveChanges();
            }
            else
            {
                HttpContext.Session.Remove(GetCartKey());
            }

            TempData["DiscountPercent"] = null;
            HttpContext.Session.Remove("DiscountPercent");
            return RedirectToAction("Success");
        }


    [HttpPost]
    public IActionResult ApplyPromo(string promoCode)
    {
        List<CartItem> cart = GetUserId() > 0
            ? _context.UserCarts.Include(c => c.Product)
                .Where(c => c.UserId == GetUserId())
                .Select(c => new CartItem
                {
                    Product = c.Product,
                    Quantity = c.Quantity
                }).ToList()
            : GetSessionCart();

        if (!cart.Any())
            return RedirectToAction("Index");

        if (promoCode?.ToUpper() == "KHAITRUONG2025")
        {
            HttpContext.Session.SetInt32("DiscountPercent", 25);
            TempData["PromoApplied"] = true; // để hiện popup nếu muốn
        }
        else
        {
            TempData["Error"] = "Mã khuyến mãi không hợp lệ.";
        }

        return RedirectToAction("Index");
    }

        public IActionResult Success()
        {
            return View();
        }
    }
}
