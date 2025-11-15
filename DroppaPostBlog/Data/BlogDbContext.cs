using DroppaPostBlog.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DroppaPostBlog.Data
{
    public class BlogDbContext : DbContext
    {

        //public class BlogDbContextFactory : IDesignTimeDbContextFactory<BlogDbContext>
        //{
        //    public BlogDbContext CreateDbContext(string[] args)
        //    {
        //        var optionsBuilder = new DbContextOptionsBuilder<BlogDbContext>();
        //        optionsBuilder.UseSqlServer("Your_Connection_String_Here");

        //        return new BlogDbContext(optionsBuilder.Options);
        //    }
        //}

        public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options)
        {
        }

        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Comments> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure relationships and constraints if needed
            modelBuilder.Entity<User>()
                .HasData(new User
                {
                    UserId = 1,
                    Name = "Admin",
                    Email = "admin@log.com",
                    PasswordHash = "hashed_password",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true
                });
        }
    }
}
