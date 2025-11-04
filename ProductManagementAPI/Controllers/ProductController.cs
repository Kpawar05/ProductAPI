using Microsoft.AspNetCore.Mvc;
using Model.Product;
using ProductManagementAPI.Repository.IRepository;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddProduct(Product product)
        {
            int result = await _unitOfWork.Products.AddProduct(product);
            return Ok(new { message = "Product added successfully", result });
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateProduct(Product product)
        {
            int result = await _unitOfWork.Products.UpdateProduct(product);
            return Ok(new { message = "Product updated successfully", result });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            int result = await _unitOfWork.Products.DeleteProduct(id);
            return Ok(new { message = "Product deleted successfully", result });
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _unitOfWork.Products.GetAllProducts();
            return Ok(products);
        }
    }
}
