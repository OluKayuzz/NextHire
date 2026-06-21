using Microsoft.EntityFrameworkCore;
using NextHire.Core.Entities;

namespace NextHire.Infrastructure.Data
{
    public class NextHireDbContext : DbContext
    {
        public NextHireDbContext(DbContextOptions<NextHireDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<CV> CVs { get; set; }
        public DbSet<JobApplication> Applications { get; set; }
    }
}

