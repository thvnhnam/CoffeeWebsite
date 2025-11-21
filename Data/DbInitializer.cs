using CoffeeWebsite.Models;

namespace CoffeeWebsite.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Categories.Any())
            {
                var coffee = new Category { Name = "Cà phê" };
                var tea = new Category { Name = "Trà" };
                context.Categories.AddRange(coffee, tea);
                context.SaveChanges();
            }

            if (!context.Products.Any())
            {
                var category = context.Categories.First();
                context.Products.AddRange(
                    new Product { Name = "Cà phê sữa đá", Price = 35000, Description = "Đậm đà, truyền thống", ImageUrl = "/images/coffee1.jpg", CategoryId = category.Id },
                    new Product { Name = "Cà phê đen đá", Price = 30000, Description = "Nguyên chất, mạnh mẽ", ImageUrl = "/images/coffee2.jpg", CategoryId = category.Id }
                );
                context.SaveChanges();
            }
        }
    }
}
