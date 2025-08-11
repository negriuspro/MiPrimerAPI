using Microsoft.EntityFrameworkCore;
using static MiPrimerAPI.models.modelo;

namespace MiPrimerAPI.repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) => _context =
        context;
        public async Task<IEnumerable<Product>> GetAllAsync() => await
        _context.Products.ToListAsync();
        public async Task<Product?> GetByIdAsync(int id) => await
        _context.Products.FindAsync(id);
        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }
    }

}
