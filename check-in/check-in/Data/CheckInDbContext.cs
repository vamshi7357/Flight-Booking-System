using Microsoft.EntityFrameworkCore;
using check_in.Models;

namespace check_in.Data
{
    public class CheckInDbContext : DbContext
    {
        public CheckInDbContext(DbContextOptions<CheckInDbContext> options) : base(options) { }

        public DbSet<CheckIn> CheckIns { get; set; }
    }
}
