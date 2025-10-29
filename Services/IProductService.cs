using MyApiProject.Models;
using System.Collections.Generic;

namespace MyApiProject.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();
        Product? GetProduct(int id);
        void CreateProduct(Product product);
    }
}
