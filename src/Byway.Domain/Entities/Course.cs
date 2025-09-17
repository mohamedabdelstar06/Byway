public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Certification { get; set; }
    public decimal Price { get; set; }
    public string ImageUrl { get; set; }
    public int TotalHours { get; set; }
    public string Level { get; set; }
    public double Rate { get; set; }
    public DateTime CreatedAt { get; set; }

    // Foreign Keys
    public int InstructorId { get; set; }
    public int CategoryId { get; set; }

    // Navigation properties
    public Instructor Instructor { get; set; }
    public Category Category { get; set; }
}