using Microsoft.EntityFrameworkCore;
using SDCoursesAPI.Entities;

namespace SDCoursesAPI.Data
{
    public class SDDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }

        public DbSet<Department> Departments { get; set; }

        public SDDbContext(DbContextOptions options)
            : base(options)
        {
        }
    }
}