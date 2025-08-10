using ClickAndBliss.Application.DTOs;
using ClickAndBliss.Domain.Interfaces;
using ClickAndBliss.Domain.Entities;

namespace ClickAndBliss.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, IUserRepository userRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
        }

        public async Task<OrderDto> GetOrderByIdAsync(int orderId, int userId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                throw new InvalidOperationException("Заказ не найден");
            }

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                Status = order.Status,
                PaymentMethod = order.PaymentMethod,
                DeliveryAddress = order.DeliveryAddress,
                TotalAmount = order.TotalAmount,
                Comment = order.Comment,
                ShippedDate = order.ShippedDate,
                DeliveredDate = order.DeliveredDate,
                OrderItems = order.OrderItems?.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    OrderId = oi.OrderId,
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice,
                    Product = oi.Product != null ? new ProductDto
                    {
                        Id = oi.Product.Id,
                        Name = oi.Product.Name,
                        Description = oi.Product.Description,
                        Price = oi.Product.Price,
                        ImageUrl = oi.Product.ImageUrl,
                        StockQuantity = oi.Product.StockQuantity,
                        Category = oi.Product.Category,
                        Brand = oi.Product.Brand,
                        AverageRating = (double)oi.Product.AverageRating,
                        ReviewCount = oi.Product.ReviewCount,
                        IsActive = oi.Product.IsActive,
                        CreatedAt = oi.Product.CreatedAt
                    } : null
                }).ToList() ?? new List<OrderItemDto>()
            };
        }

        public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _orderRepository.GetByUserIdAsync(userId);
            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderDate = o.OrderDate,
                Status = o.Status,
                PaymentMethod = o.PaymentMethod,
                DeliveryAddress = o.DeliveryAddress,
                TotalAmount = o.TotalAmount,
                Comment = o.Comment,
                ShippedDate = o.ShippedDate,
                DeliveredDate = o.DeliveredDate,
                OrderItems = o.OrderItems?.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    OrderId = oi.OrderId,
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice,
                    Product = oi.Product != null ? new ProductDto
                    {
                        Id = oi.Product.Id,
                        Name = oi.Product.Name,
                        Description = oi.Product.Description,
                        Price = oi.Product.Price,
                        ImageUrl = oi.Product.ImageUrl,
                        StockQuantity = oi.Product.StockQuantity,
                        Category = oi.Product.Category,
                        Brand = oi.Product.Brand,
                        AverageRating = oi.Product.AverageRating,
                        ReviewCount = oi.Product.ReviewCount,
                        IsActive = oi.Product.IsActive,
                        CreatedAt = oi.Product.CreatedAt
                    } : null
                }).ToList() ?? new List<OrderItemDto>()
            }).ToList();
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderDate = o.OrderDate,
                Status = o.Status,
                PaymentMethod = o.PaymentMethod,
                DeliveryAddress = o.DeliveryAddress,
                TotalAmount = o.TotalAmount,
                Comment = o.Comment,
                ShippedDate = o.ShippedDate,
                DeliveredDate = o.DeliveredDate,
                OrderItems = o.OrderItems?.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    OrderId = oi.OrderId,
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice,
                    Product = oi.Product != null ? new ProductDto
                    {
                        Id = oi.Product.Id,
                        Name = oi.Product.Name,
                        Description = oi.Product.Description,
                        Price = oi.Product.Price,
                        ImageUrl = oi.Product.ImageUrl,
                        StockQuantity = oi.Product.StockQuantity,
                        Category = oi.Product.Category,
                        Brand = oi.Product.Brand,
                        AverageRating = oi.Product.AverageRating,
                        ReviewCount = oi.Product.ReviewCount,
                        IsActive = oi.Product.IsActive,
                        CreatedAt = oi.Product.CreatedAt
                    } : null
                }).ToList() ?? new List<OrderItemDto>()
            });
        }

        public async Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto createOrderDto)
        {
            // Проверяем существование пользователя
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidOperationException("Пользователь не найден");
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                PaymentMethod = createOrderDto.PaymentMethod,
                DeliveryAddress = createOrderDto.DeliveryAddress,
                Comment = createOrderDto.Comment
            };

            // Вычисляем общую сумму на основе элементов заказа
            decimal totalAmount = 0;
            foreach (var item in createOrderDto.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product == null)
                {
                    throw new InvalidOperationException($"Продукт с ID {item.ProductId} не найден");
                }
                totalAmount += product.Price * item.Quantity;
            }
            order.TotalAmount = totalAmount;

            var createdOrder = await _orderRepository.CreateAsync(order);

            return new OrderDto
            {
                Id = createdOrder.Id,
                UserId = createdOrder.UserId,
                OrderDate = createdOrder.OrderDate,
                Status = createdOrder.Status,
                PaymentMethod = createdOrder.PaymentMethod,
                DeliveryAddress = createdOrder.DeliveryAddress,
                TotalAmount = createdOrder.TotalAmount,
                Comment = createdOrder.Comment,
                ShippedDate = createdOrder.ShippedDate,
                DeliveredDate = createdOrder.DeliveredDate
            };
        }

        public async Task<OrderDto> UpdateOrderAsync(int id, OrderDto orderDto)
        {
            var existingOrder = await _orderRepository.GetByIdAsync(id);
            if (existingOrder == null)
            {
                throw new InvalidOperationException("Заказ не найден");
            }

            existingOrder.Status = orderDto.Status;
            existingOrder.PaymentMethod = orderDto.PaymentMethod;
            existingOrder.DeliveryAddress = orderDto.DeliveryAddress;
            existingOrder.TotalAmount = orderDto.TotalAmount;
            existingOrder.Comment = orderDto.Comment;
            existingOrder.ShippedDate = orderDto.ShippedDate;
            existingOrder.DeliveredDate = orderDto.DeliveredDate;

            var updatedOrder = await _orderRepository.UpdateAsync(existingOrder);

            return new OrderDto
            {
                Id = updatedOrder.Id,
                UserId = updatedOrder.UserId,
                OrderDate = updatedOrder.OrderDate,
                Status = updatedOrder.Status,
                PaymentMethod = updatedOrder.PaymentMethod,
                DeliveryAddress = updatedOrder.DeliveryAddress,
                TotalAmount = updatedOrder.TotalAmount,
                Comment = updatedOrder.Comment,
                ShippedDate = updatedOrder.ShippedDate,
                DeliveredDate = updatedOrder.DeliveredDate
            };
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                throw new InvalidOperationException("Заказ не найден");
            }

            await _orderRepository.DeleteAsync(id);
        }

        public async Task<OrderDto> UpdateOrderStatusAsync(int orderId, string status)
        {
            var existingOrder = await _orderRepository.GetByIdAsync(orderId);
            if (existingOrder == null)
            {
                throw new InvalidOperationException("Заказ не найден");
            }

            existingOrder.Status = status;
            if (status == "Shipped")
            {
                existingOrder.ShippedDate = DateTime.UtcNow;
            }
            else if (status == "Delivered")
            {
                existingOrder.DeliveredDate = DateTime.UtcNow;
            }

            var updatedOrder = await _orderRepository.UpdateAsync(existingOrder);

            return new OrderDto
            {
                Id = updatedOrder.Id,
                UserId = updatedOrder.UserId,
                OrderDate = updatedOrder.OrderDate,
                Status = updatedOrder.Status,
                PaymentMethod = updatedOrder.PaymentMethod,
                DeliveryAddress = updatedOrder.DeliveryAddress,
                TotalAmount = updatedOrder.TotalAmount,
                Comment = updatedOrder.Comment,
                ShippedDate = updatedOrder.ShippedDate,
                DeliveredDate = updatedOrder.DeliveredDate
            };
        }

        public async Task<bool> CancelOrderAsync(int orderId, int userId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null || order.UserId != userId)
            {
                return false;
            }

            if (order.Status == "Cancelled" || order.Status == "Delivered")
            {
                return false;
            }

            order.Status = "Cancelled";
            await _orderRepository.UpdateAsync(order);
            return true;
        }
    }
}
