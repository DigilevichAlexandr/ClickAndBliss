using ClickAndBliss.Domain.Entities;

namespace ClickAndBliss.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order> CreateAsync(Order order);
        Task<Order> UpdateAsync(Order order);
        Task DeleteAsync(int id);
        
        // Добавляем недостающий метод
        Task<Order> AddAsync(Order order);
    }
}
