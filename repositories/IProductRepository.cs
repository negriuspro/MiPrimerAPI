using static MiPrimerAPI.models.modelo;

namespace MiPrimerAPI.repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(); // Trae todoslos productos
Task<Product?> GetByIdAsync(int id); // Traeproducto por ID
        Task AddAsync(Product product); // Guarda unproducto nuevo
}
}
