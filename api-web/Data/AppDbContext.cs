using api_web.Models;
using Microsoft.EntityFrameworkCore;

namespace api_web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Carro> Carros { get; set; }
    }
}
