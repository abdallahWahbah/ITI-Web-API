using _1_API_Basics.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _1_API_Basics.DAL
{
    public class ITIDbContext: IdentityDbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public ITIDbContext() { }
        public ITIDbContext(DbContextOptions<ITIDbContext> options) : base(options) { }
    } 
}
