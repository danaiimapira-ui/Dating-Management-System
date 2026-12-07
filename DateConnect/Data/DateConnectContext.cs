using DateConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace DateConnect.Data
{
    public class DateConnectContext : DbContext
    {
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost;Database=DateConnectDB;Integrated Security=True;TrustServerCertificate=True;");
        }
    
    }
}
