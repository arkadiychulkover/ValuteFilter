using Microsoft.EntityFrameworkCore;
using ValuteFilter.Models;

namespace ValuteFilter.Data
{
    public class ValuteFilterContext : DbContext
    {
        public ValuteFilterContext(DbContextOptions<ValuteFilterContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}