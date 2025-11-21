using Microsoft.AspNetCore.Mvc;
using CoffeeWebsite.Data;
using System.Linq;

namespace CoffeeWebsite.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public CartSummaryViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            int count = 0;
            var idClaim = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (idClaim != null)
            {
                int userId = int.Parse(idClaim.Value);
                count = _context.UserCarts.Where(c => c.UserId == userId).Sum(c => c.Quantity);
            }
            else
            {
                // Giỏ hàng khách (session)
                var cart = HttpContext.Session.GetObjectFromJson<List<Models.CartItem>>("cart_guest");
                if (cart != null)
                    count = cart.Sum(x => x.Quantity);
            }

            return View(count);
        }
    }
}
