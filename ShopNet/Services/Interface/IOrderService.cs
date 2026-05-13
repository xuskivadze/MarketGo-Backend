using ShopNet.Dto;

namespace ShopNet.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> GetOrderByIdAsync(int id);
        Task<IReadOnlyList<OrderResponseDto>> GetUserOrdersAsync(int userId);
        Task<IReadOnlyList<OrderResponseDto>> GetAllOrdersAsync();
        Task<OrderResponseDto> CreateOrderAsync(int userId, OrderCreateDto dto);
        Task<bool> UpdateOrderStatusAsync(int id, string status);
        Task<bool> DeleteOrderAsync(int id);
    }
}