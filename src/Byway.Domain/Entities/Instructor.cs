namespace Byway.Domain.Entities;

public class Instructor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string JobTitle { get; set; }
    public string Description { get; set; }
    public int? Rate { get; set; }
    public string ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public ICollection<Course> Courses { get; set; }
}