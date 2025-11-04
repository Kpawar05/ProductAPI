using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Model.Product;
using ProductManagementAPI.Repository.IRepository;

namespace ProductManagementAPI.Repository
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _dbContext;

        public ProductService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddProduct(Product product)
        {
            var parameters = new[]
            {
                new MySqlParameter("@p_ProductName", product.ProductName),
                new MySqlParameter("@p_Price", product.Price),
                new MySqlParameter("@p_CompanyId", product.CompanyId)
            };

            var query = "CALL sp_product_add(@p_ProductName, @p_Price, @p_CompanyId)";
            return await _dbContext.Database.ExecuteSqlRawAsync(query, parameters);
        }

        public async Task<int> UpdateProduct(Product product)
        {
            var parameters = new[]
            {
                new MySqlParameter("@p_ProductId", product.ProductId),
                new MySqlParameter("@p_ProductName", product.ProductName),
                new MySqlParameter("@p_Price", product.Price)
            };

            var query = "CALL sp_product_update(@p_ProductId, @p_ProductName, @p_Price)";
            return await _dbContext.Database.ExecuteSqlRawAsync(query, parameters);
        }

        public async Task<int> DeleteProduct(int productId)
        {
            var parameters = new[] { new MySqlParameter("@p_ProductId", productId) };
            var query = "CALL sp_product_delete(@p_ProductId)";
            return await _dbContext.Database.ExecuteSqlRawAsync(query, parameters);
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _dbContext.Products.FromSqlRaw("CALL sp_product_getAll()").ToListAsync();
        }
    }
}
