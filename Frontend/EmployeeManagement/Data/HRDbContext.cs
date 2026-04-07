using Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EmployeeManagement.Data
{
    public class HRDbContext : DbContext
    {
        public HRDbContext(DbContextOptions<HRDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Titles> titles { get; set; }

        public DbSet<Departments> departments { get; set; }

        public DbSet<Job> jobs { get; set; }

        public DbSet<Position> position { get; set; }   

        public DbSet<Buildings> buildings { get; set; }

        public DbSet<Employee> employees { get; set; }

        public DbSet<Profile> profiles { get; set; }

        public DbSet<EmployeePosition> employeesPosition { get; set; }

    }
}
