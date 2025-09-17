namespace Byway.Domain.Entities;
public class Order
{
    public int Id { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }

    // Foreign Key
    public int UserId { get; set; }
    public User User { get; set; }

    // Navigation property
    public ICollection<OrderDetail> OrderDetails { get; set; }
}

