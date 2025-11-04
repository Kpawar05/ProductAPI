using Model.Product;

namespace ProductManagementAPI.Repository.IRepository
{
    public interface IProductService
    {
        Task<int> AddProduct(Product product);
        Task<int> UpdateProduct(Product product);
        Task<int> DeleteProduct(int productId);
        Task<List<Product>> GetAllProducts();
    }
}
