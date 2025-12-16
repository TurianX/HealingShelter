using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Required for Identity
using Microsoft.EntityFrameworkCore;
using HealingShelter.Models;

namespace HealingShelter.Data
{
    // Changed inheritance to IdentityDbContext to support Users/Roles
    public class HsDbContext : IdentityDbContext 
    {
        public HsDbContext(DbContextOptions<HsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Payment> Payments { get; set; }
		public DbSet<Book> Books { get; set; }
		public DbSet<Promotion> Promotions { get; set; }
    }
}