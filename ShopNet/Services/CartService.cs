using AutoMapper;
using ShopNet.Dto;
using ShopNet.Entity;
using ShopNet.Interfaces;
using ShopNet.Repository;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ShopNet.Services
{
    public class CartService : ICartService
    {
        private readonly IGenericRepository<Cart> _cartRepo;
        private readonly IGenericRepository<CartItem> _itemRepo;
        private readonly IMapper _mapper;

        public CartService(IGenericRepository<Cart> cartRepo, IGenericRepository<CartItem> itemRepo, IMapper mapper)
        {
            _cartRepo = cartRepo;
            _itemRepo = itemRepo;
            _mapper = mapper;
        }

        public async Task<CartResponseDto> GetCartByUserIdAsync(int userId)
        {
            var cart = (await _cartRepo.GetAsync(c => c.UserId == userId, includeProperties: "Items.Product.Images")).FirstOrDefault();
            return _mapper.Map<CartResponseDto>(cart);
        }

        public async Task AddItemToCartAsync(int userId, CartUpdateDto dto)
        {
            var cart = (await _cartRepo.GetAsync(c => c.UserId == userId)).FirstOrDefault();

            if (cart == null)
            {
                cart = new Cart { UserId = userId, CreatedAt = DateTime.UtcNow };
                await _cartRepo.AddAsync(cart);
                await _cartRepo.SaveChangesAsync();
            }

            var items = await _itemRepo.GetAsync(i => i.CartId == cart.Id && i.ProductId == dto.ProductId);
            var existingItem = items.FirstOrDefault();

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
                _itemRepo.Update(existingItem);
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };
                await _itemRepo.AddAsync(newItem);
            }

            await _itemRepo.SaveChangesAsync();
        }

        public async Task RemoveItemFromCartAsync(int cartItemId)
        {
            var item = await _itemRepo.GetByIdAsync(cartItemId);
            if (item != null)
            {
                _itemRepo.Delete(item);
                await _itemRepo.SaveChangesAsync();
            }
        }

        public async Task UpdateItemQuantityAsync(int userId, CartUpdateDto dto)
        {
            var cart = (await _cartRepo.GetAsync(c => c.UserId == userId)).FirstOrDefault();

            if (cart != null)
            {
                var item = (await _itemRepo.GetAsync(i => i.CartId == cart.Id && i.ProductId == dto.ProductId)).FirstOrDefault();

                if (item != null)
                {
                    item.Quantity = dto.Quantity;

                    if (item.Quantity <= 0)
                    {
                        _itemRepo.Delete(item);
                    }
                    else
                    {
                        _itemRepo.Update(item);
                    }

                    await _itemRepo.SaveChangesAsync();
                }
            }
        }

        public async Task ClearCartAsync(int userId)
        {
            var cart = (await _cartRepo.GetAsync(c => c.UserId == userId, includeProperties: "Items")).FirstOrDefault();

            if (cart != null && cart.Items != null)
            {
                foreach (var item in cart.Items)
                {
                    _itemRepo.Delete(item);
                }
                await _itemRepo.SaveChangesAsync();
            }
        }
    }
}