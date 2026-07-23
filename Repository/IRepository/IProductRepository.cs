using System;
using Ecommerce.Models;

namespace Ecommerce.Repository.IRepository;

public interface IProductRepository
{
    ICollection<Product> GetProducts();
    ICollection<Product> GetProductsInPages(int pageNumber, int pageSize);
    int GetTotalProducts();
    ICollection<Product> GetProductsForCategory(int categoryId);
    ICollection<Product> SearchProducts(string searchTerm);
    Product? GetProduct(int id);
    bool BuyProduct(string name, int quantity);
    bool ProductExists(int id);
    bool ProductExists(string name);
    bool CreateProduct(Product product);
    bool UpadateProduct(Product product);
    bool DeleteProduct(Product product);
    bool Save();
}
