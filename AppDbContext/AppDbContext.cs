using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using static MiPrimerAPI.models.modelo;

namespace MiPrimerAPI
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :
        base(options)
        { }
        public DbSet<Product> Products { get; set; }
    }
}
