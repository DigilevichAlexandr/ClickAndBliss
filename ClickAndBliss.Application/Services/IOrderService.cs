using ClickAndBliss.Application.DTOs;

namespace ClickAndBliss.Application.Services;

public interface IOrderService
{
    Task<OrderDto> GetOrderByIdAsync(int orderId, int userId);
    
    Task<List<OrderDto>> GetUserOrdersAsync(int userId);
    
    Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto createOrderDto);
    
    Task<OrderDto> UpdateOrderStatusAsync(int orderId, string status);
    
    Task<bool> CancelOrderAsync(int orderId, int userId);
}
