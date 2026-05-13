using AutoMapper;
using Microsoft.AspNetCore.Cors.Infrastructure;
using ShopNet.Data;
using ShopNet.Dto;
using ShopNet.Entity;
using ShopNet.Interfaces;
using ShopNet.Repository;
using System.Linq;

namespace ShopNet.Services
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IMapper _mapper;
        private readonly ICartService _cartService;
        private readonly AppDbContext _context;

        public OrderService(IGenericRepository<Order> orderRepo, IMapper mapper, ICartService cartService, AppDbContext context)
        {
            _orderRepo = orderRepo;
            _mapper = mapper;
            _cartService = cartService;
            _context = context;
        }

        public async Task<IReadOnlyList<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepo.GetAsync(
                predicate: x => true,
                includeProperties: "OrderItems.Product.Images"
            );

            return _mapper.Map<IReadOnlyList<OrderResponseDto>>(orders.ToList());
        }

        public async Task<OrderResponseDto> GetOrderByIdAsync(int id)
        {
            var order = (await _orderRepo.GetAsync(
                o => o.Id == id,
                includeProperties: "OrderItems.Product")).FirstOrDefault();

            return _mapper.Map<OrderResponseDto>(order);
        }

        public async Task<IReadOnlyList<OrderResponseDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _orderRepo.GetAsync(
                o => o.UserId == userId,
                includeProperties: "OrderItems.Product"
            );

            return _mapper.Map<IReadOnlyList<OrderResponseDto>>(orders.ToList());
        }

        public async Task<OrderResponseDto> CreateOrderAsync(int userId, OrderCreateDto dto)
        {
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null || !cart.Items.Any())
                throw new Exception("not");

            var order = new Order
            {
                UserId = userId,
                ShippingAddress = dto.ShippingAddress,
                PaymentMethod = dto.PaymentMethod,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.PENDING,
                OrderItems = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in cart.Items)
            {
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                };

                total += orderItem.Price * orderItem.Quantity;
                order.OrderItems.Add(orderItem);
            }

            order.TotalAmount = total;

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveChangesAsync();

            await _cartService.ClearCartAsync(userId);

            return await GetOrderByIdAsync(order.Id);
        }
        public async Task<bool> UpdateOrderStatusAsync(int id, string status)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null) return false;

            if (Enum.TryParse<OrderStatus>(status, true, out var newStatus))
            {
                order.Status = newStatus;
                _orderRepo.Update(order);
                return await _orderRepo.SaveChangesAsync();
            }

            return false;
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null) return false;

            _orderRepo.Delete(order);
            return await _orderRepo.SaveChangesAsync();
        }
    }
}