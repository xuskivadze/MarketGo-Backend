using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopNet.ApiResponse;
using ShopNet.Dto;
using ShopNet.Helpers;
using ShopNet.Interfaces;

namespace ShopNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _service;

        public CartsController(ICartService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        [ProducesResponseType(typeof(ApiResponse<CartResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetCart(int userId)
        {
            try
            {
                var cart = await _service.GetCartByUserIdAsync(userId);
                if (cart == null) return $"Cart not found.".ToNotFoundResponse();
                return cart.ToOkResponse();
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }

        [HttpPost("{userId}/items")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<ActionResult> AddItem(int userId, CartUpdateDto dto)
        {
            try
            {
                await _service.AddItemToCartAsync(userId, dto);
                return "Item added".ToOkResponse();
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }

        [HttpDelete("items/{itemId}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<ActionResult> RemoveItem(int itemId)
        {
            try
            {
                await _service.RemoveItemFromCartAsync(itemId);
                return "Item deleted.".ToOkResponse();
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }

        [HttpPut("{userId}/items")]
        public async Task<ActionResult> UpdateQuantity(int userId, CartUpdateDto dto)
        {
            try
            {
                await _service.UpdateItemQuantityAsync(userId, dto);
                return "Quantity updated successfully".ToOkResponse();
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }

        [HttpDelete("clear/{userId}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
       public async Task<ActionResult> ClearCart(int userId)
         {
            try
            {
                await _service.ClearCartAsync(userId);
                return "Cart cleared successfully".ToOkResponse();
             }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
}
         }
}