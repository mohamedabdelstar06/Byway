namespace Byway.Domain.Entities;
public class OrderDetail
{
    public int Id { get; set; }
    public decimal Price { get; set; }

    // Foreign Keys
    public int OrderId { get; set; }
    public int CourseId { get; set; }

    // Navigation properties
    public Order Order { get; set; }
    public Course Course { get; set; }
}