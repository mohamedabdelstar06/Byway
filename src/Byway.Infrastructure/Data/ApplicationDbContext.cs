using Byway.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Byway.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        DbSet<Instructor> instructors { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
{
    // Make Email unique and required
    entity.HasIndex(e => e.Email).IsUnique();
    entity.Property(e => e.Email).IsRequired();

    // Make Username unique and required
    entity.HasIndex(e => e.Username).IsUnique();
    entity.Property(e => e.Username).IsRequired();

    // PasswordHash is required
    entity.Property(e => e.PasswordHash).IsRequired();
});

            modelBuilder.Entity<Course>(entity =>
            {
                // Course Title is required
                entity.Property(e => e.Title).IsRequired();

                // Price and TotalHours are required
                entity.Property(e => e.Price).IsRequired();
                entity.Property(e => e.TotalHours).IsRequired();

                // Define the relationship with Instructor (One-to-Many)
                entity.HasOne(c => c.Instructor)
                      .WithMany(i => i.Courses)
                      .HasForeignKey(c => c.InstructorId)
                      .OnDelete(DeleteBehavior.Restrict); // يمنع حذف مدرب لديه كورسات

                // Define the relationship with Category (One-to-Many)
                entity.HasOne(c => c.Category)
                      .WithMany(cat => cat.Courses)
                      .HasForeignKey(c => c.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Cart>(entity =>
            {
                // One-to-One relationship with User
                entity.HasOne(c => c.User)
                      .WithOne() // No navigation property on User side
                      .HasForeignKey<Cart>(c => c.UserId)
                      .IsRequired();
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                // Many-to-One relationship with Cart
                entity.HasOne(ci => ci.Cart)
                      .WithMany(c => c.CartItems)
                      .HasForeignKey(ci => ci.CartId);

                // Many-to-One relationship with Course
                entity.HasOne(ci => ci.Course)
                      .WithMany() // No navigation property on Course side
                      .HasForeignKey(ci => ci.CourseId);
            });

            modelBuilder.Entity<Order>(entity =>
{
    // Many-to-One relationship with User
    entity.HasOne(o => o.User)
          .WithMany() // No navigation property on User side
          .HasForeignKey(o => o.UserId);
});

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                // Many-to-One relationship with Order
                entity.HasOne(od => od.Order)
                      .WithMany(o => o.OrderDetails)
                      .HasForeignKey(od => od.OrderId);

                // Many-to-One relationship with Course
                entity.HasOne(od => od.Course)
                      .WithMany() // No navigation property on Course side
                      .HasForeignKey(od => od.CourseId)
                      .OnDelete(DeleteBehavior.Restrict); // يمنع حذف كورس تم شراؤه
            });
        }
    }
}
