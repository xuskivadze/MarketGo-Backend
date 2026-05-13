using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopNet.ApiResponse;
using ShopNet.Dto;
using ShopNet.Helpers;
using ShopNet.Interfaces;

namespace ShopNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;
        public CategoriesController(ICategoryService service) => _service = service;

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CategoryResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> Get()
        {
            try
            {
                var res = await _service.GetCategoriesAsync();
                return res.ToOkResponse("Categories successfully uploaded");
            }
            catch (Exception ex) 
            { return ex.Message.ToBadRequestResponse(); }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Get(int id)
        {
            try
            {
                var res = await _service.GetCategoryByIdAsync(id);
                return res == null ? "Not found".ToNotFoundResponse() : res.ToOkResponse();
            }
            catch (Exception ex) 
            { return ex.Message.ToBadRequestResponse(); }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), StatusCodes.Status201Created)]
        public async Task<ActionResult> Create(CategoryCreateDto dto)
        {
            try
            {
                var res = await _service.CreateCategoryAsync(dto);
                return res.ToOkResponse("Successfully created");
            }
            catch (Exception ex)
            {
                var realMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return realMessage.ToBadRequestResponse();
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteCategoryAsync(id);

                if (!result)
                    return "Category not found".ToNotFoundResponse();

                return "Category deleted successfully".ToOkResponse();
            }
            catch (Exception ex)
            {
                var realMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return realMessage.ToBadRequestResponse();
            }
        }
    }
}