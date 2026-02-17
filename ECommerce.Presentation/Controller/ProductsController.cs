using ECommerce.Presentation.Attributes;
using ECommerce.Services_Abstraction;
using ECommerce.Shared;
using ECommerce.Shared.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controller
{
    public class ProductsController : APIBaseController
    {
        private readonly IProductService productService;

        public ProductsController(IProductService _productService)
        {
            productService = _productService;
        }

        [HttpGet]
        [RedisCache]
        // GET : BaseUrl/api/Products
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProducts([FromQuery] ProductQueryParams queryParams)
        {
            var products = await productService.GetAllProductsAsync(queryParams);
            return Ok(products);
        }

        [HttpGet("{id}")]
        // GET : BaseUrl/api/Products/{id}
        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {
            var product = await productService.GetProductByIdAsync(id);
            return HandleResult<ProductDTO>(product);
        }


        [HttpGet("types")]
        // GET : BaseUrl/api/Products/types
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetTypes()
        {
            var types = await productService.GetAllTypesAsync();
            return Ok(types);
        }
        [HttpGet("brands")]
        // GET : BaseUrl/api/Products/brands
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetBrands()
        {
            var brands = await productService.GetAllBrandsAsync();
            return Ok(brands);
        }



    }
}
