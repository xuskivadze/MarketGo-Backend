using ShopNet.Dto;
namespace ShopNet.Interfaces
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartByUserIdAsync(int userId);
        Task AddItemToCartAsync(int userId, CartUpdateDto dto);
        Task RemoveItemFromCartAsync(int cartItemId);
        Task UpdateItemQuantityAsync(int userId, CartUpdateDto dto);
        Task ClearCartAsync(int userId);

        
    }
}