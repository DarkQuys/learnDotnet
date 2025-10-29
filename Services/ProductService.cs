using MyApiProject.Models;
using MyApiProject.Repositories;

namespace MyApiProject.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Product> GetAllProducts() => _repo.GetAll();

        public Product? GetProduct(int id) => _repo.GetById(id);

        public void CreateProduct(Product product) => _repo.Add(product);
    }
}
