namespace Byway.Domain.Entities;

public class CartItem
{
    public int Id { get; set; }

    // Foreign Keys
    public int CartId { get; set; }
    public int CourseId { get; set; }

    // Navigation properties
    public Cart Cart { get; set; }
    public Course Course { get; set; }
}