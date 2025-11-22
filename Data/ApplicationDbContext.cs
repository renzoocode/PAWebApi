using Microsoft.EntityFrameworkCore;
using ProjectApplication.Integration.Entities;

namespace ProjectApplication.webapi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<SupplyItem> SupplyItems { get; set; }
    }
}
