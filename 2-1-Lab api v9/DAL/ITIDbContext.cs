using _2_Lab_v9.Models;
using Microsoft.EntityFrameworkCore;

namespace _2_Lab_v9.DAL
{
    public class ITIDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }

        public ITIDbContext() { }
        public ITIDbContext(DbContextOptions<ITIDbContext> options) :base(options) { }

    }
}
