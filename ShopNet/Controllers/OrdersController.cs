using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopNet.ApiResponse;
using ShopNet.Dto;
using ShopNet.Helpers;
using ShopNet.Interfaces;
using System.Security.Claims;

namespace ShopNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;
        public OrdersController(IOrderService service) => _service = service;

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var res = await _service.GetAllOrdersAsync();
                return res.ToOkResponse("All orders retrieved");
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }

        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetUserOrders(int userId)
        {
            try
            {
                var res = await _service.GetUserOrdersAsync(userId);
                return res.ToOkResponse();
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }

        [HttpPut("{id}/status")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<ActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            try
            {
                var result = await _service.UpdateOrderStatusAsync(id, status);
                if (!result) return "Order not found".ToNotFoundResponse();

                return "Order status updated successfully".ToOkResponse();
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status201Created)]
        public async Task<ActionResult> PlaceOrder(OrderCreateDto dto)
        {
            try
            {

                if (string.IsNullOrEmpty(dto.BasketId))
                    return "BasketId is required".ToBadRequestResponse();

                if (!int.TryParse(dto.BasketId, out int userId))
                    return "Invalid BasketId format".ToBadRequestResponse();

                var order = await _service.CreateOrderAsync(userId, dto);
                return order.ToOkResponse("Order placed successfully");
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }


        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<ActionResult> DeleteOrder(int id)
        {
            try
            {
                var result = await _service.DeleteOrderAsync(id);

                if (!result)
                    return "Order not found or could not be deleted".ToNotFoundResponse();

                return "Order deleted successfully".ToOkResponse();
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }
    }
}