namespace CoffeeWebsite.Models
{
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal TotalAmount { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Status { get; set; } = "Đang xử lý";

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
}