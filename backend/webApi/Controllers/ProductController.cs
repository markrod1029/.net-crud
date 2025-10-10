using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webApi.Repositories;
using webApi.Models;

namespace webApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        //private readonly ILogger<ProductController> _logger;
        private readonly IRepository<Product> _productRepo;
            public ProductController(IRepository<Product> productRepo)
            {
                //_logger = logger;
                _productRepo = productRepo;
            }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _productRepo.GetAll());
        
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) => (await _productRepo.GetById(id)) is Product product ? Ok(product) : NotFound();

        [HttpPost]
        public async Task<IActionResult> Create(Product product) => Ok(await _productRepo.Add(product));
        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product) => id != product.Id ? BadRequest() : Ok(await _productRepo.Update(product));
      
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) => Ok(await _productRepo.Delete(id));


    }

}
