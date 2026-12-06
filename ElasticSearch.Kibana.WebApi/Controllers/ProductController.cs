using ElasticSearch.Kibana.WebApi.Models;
using ElasticSearch.Kibana.WebApi.Models.Dtos;
using ElasticSearch.Kibana.WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ElasticSearch.Kibana.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductDataService _productDataService;
        public ProductController(ProductDataService productDataService)
        {
            _productDataService = productDataService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetProducts()
        {
            var response = await _productDataService.GetProductsAsync();

            return Ok(response);
        }

        [HttpPost("create")]
        public async Task<IActionResult> ProductCreate([FromBody] CreateProductDto product)
        {
            var productNew = new Product
            {
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                Description = product.Description
            };

            var res = await _productDataService.CreateProductAsync(productNew);

            return Ok(res);
        }

        [HttpPut("update")]
        public async Task<IActionResult> ProductUpdate([FromBody] UpdateProductDto product)
        {
            var res = await _productDataService.UpdateProductAsync(product);

            return Ok(res);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> ProductDelete(Guid id)
        {
            var res = await _productDataService.DeleteProductAsync(id);

            return Ok(res);
        }
       
        [HttpGet("fakerdata/{fakerCount}")]
        public async Task<IActionResult> FakerProducts(int fakerCount)
        {
            var res = await _productDataService.FakerCreateProductAsync(fakerCount);

            return Ok(res);
        }
    }
}
