using ClickAndBliss.Domain.Entities;
using ClickAndBliss.Domain.Interfaces;
using ClickAndBliss.Application.DTOs;

namespace ClickAndBliss.Web.Services;

public class CartService
{
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(
        IProductRepository productRepository,
        IUserRepository userRepository,
        IOrderRepository orderRepository,
        IHttpContextAccessor httpContextAccessor)
    {
        _productRepository = productRepository;
        _userRepository = userRepository;
        _orderRepository = orderRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<CartItemDto>> GetCartItemsAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user?.CartItems == null) return new List<CartItemDto>();

        var cartItems = new List<CartItemDto>();
        foreach (var item in user.CartItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                cartItems.Add(new CartItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    ProductImageUrl = product.ImageUrl,
                    UnitPrice = product.Price,
                    Quantity = item.Quantity
                    // TotalPrice вычисляется автоматически через свойство
                });
            }
        }

        return cartItems;
    }

    public async Task AddToCartAsync(int userId, int productId, int quantity = 1)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) throw new ArgumentException("Пользователь не найден");

        var existingItem = user.CartItems?.FirstOrDefault(ci => ci.ProductId == productId);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            var cartItem = new ShoppingCartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity
            };
            user.CartItems ??= new List<ShoppingCartItem>();
            user.CartItems.Add(cartItem);
        }

        await _userRepository.UpdateAsync(user);
    }

    public async Task UpdateCartItemQuantityAsync(int userId, int cartItemId, int quantity)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user?.CartItems == null) return;

        var cartItem = user.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
        if (cartItem != null)
        {
            if (quantity <= 0)
            {
                user.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
            }

            await _userRepository.UpdateAsync(user);
        }
    }

    public async Task RemoveFromCartAsync(int userId, int cartItemId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user?.CartItems == null) return;

        var cartItem = user.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
        if (cartItem != null)
        {
            user.CartItems.Remove(cartItem);
            await _userRepository.UpdateAsync(user);
        }
    }

    public async Task ClearCartAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user?.CartItems != null)
        {
            user.CartItems.Clear();
            await _userRepository.UpdateAsync(user);
        }
    }

    public async Task<decimal> GetCartTotalAsync(int userId)
    {
        var cartItems = await GetCartItemsAsync(userId);
        return cartItems.Sum(item => item.TotalPrice);
    }

    public async Task<OrderDto> CreateOrderFromCartAsync(int userId, string paymentMethod)
    {
        var cartItems = await GetCartItemsAsync(userId);
        if (!cartItems.Any()) throw new InvalidOperationException("Корзина пуста");

        var totalAmount = cartItems.Sum(item => item.TotalPrice);

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            PaymentMethod = paymentMethod,
            Status = "Confirmed",
            DeliveryMethod = "Курьер", // По умолчанию
            DeliveryAddress = "Адрес будет указан при оформлении"
        };

        order.OrderItems = cartItems.Select(item => new OrderItem
        {
            ProductId = item.ProductId,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            TotalPrice = item.TotalPrice
        }).ToList();

        var createdOrder = await _orderRepository.AddAsync(order);
        await ClearCartAsync(userId);

        return new OrderDto
        {
            Id = createdOrder.Id,
            UserId = createdOrder.UserId,
            OrderDate = createdOrder.OrderDate,
            Status = createdOrder.Status,
            PaymentMethod = createdOrder.PaymentMethod,
            DeliveryMethod = createdOrder.DeliveryMethod,
            DeliveryAddress = createdOrder.DeliveryAddress,
            TotalAmount = createdOrder.TotalAmount,
            OrderItems = createdOrder.Items?.Select(item => new OrderItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.TotalPrice
            }).ToList() ?? new List<OrderItemDto>()
        };
    }
}


