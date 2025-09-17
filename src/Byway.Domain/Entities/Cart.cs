namespace Byway.Domain.Entities;
public class Cart
{
    public int Id { get; set; }

    // Foreign Key to User
    public int UserId { get; set; }
    public User User { get; set; }

    // Navigation property
    public ICollection<CartItem> CartItems { get; set; }
}
