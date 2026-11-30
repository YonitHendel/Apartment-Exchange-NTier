using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class ApartmentDBContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Apartment> Apartments { get; set; }
        public DbSet<ExchangeRequest> ExchangeRequests { get; set; }
        public DbSet<Exchange> Exchanges { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Apartment_ExchangeDB;Integrated Security=True;Connect Timeout=30;Encrypt=False");
            }
        }
    }
}
