using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopNet.ApiResponse;
using ShopNet.Dto;
using ShopNet.Helpers;
using ShopNet.Interfaces;
using ShopNet.Page;
using ShopNet.Services;

namespace ShopNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductsController(IProductService service) => _service = service;

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetProducts(
            [FromQuery] int? categoryId,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string? search,
            [FromQuery] string? sort,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _service.GetProductsAsync(categoryId, minPrice, maxPrice, search, sort, pageIndex, pageSize);

            return result.ToOkResponse();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult> Get(int id)
        {
            try
            {
                var res = await _service.GetProductByIdAsync(id);
                return res == null ? "Product not found.".ToNotFoundResponse() : res.ToOkResponse();
            }
            catch (Exception ex)
            { return ex.Message.ToBadRequestResponse(); }
        }

        [HttpGet("low-stock")]
        public async Task<ActionResult<List<ProductResponseDto>>> GetLowStock()
        {
            return await _service.GetLowStockProductsAsync();
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status201Created)]
        public async Task<ActionResult> Create(ProductCreateUpdateDto dto)
        {
            try { return (await _service.CreateProductAsync(dto)).ToOkResponse("Added"); }
            catch (Exception ex)
            { return ex.Message.ToBadRequestResponse(); }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, ProductCreateUpdateDto dto)
        {
            try
            {
                await _service.UpdateProductAsync(id, dto);
                return "Updated".ToOkResponse();
            }
            catch (Exception ex)
            { return ex.Message.ToBadRequestResponse(); }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteProductAsync(id);
                return "Deleted".ToOkResponse();
            }
            catch (Exception ex)
            { return ex.Message.ToBadRequestResponse(); }
        }
    }
}