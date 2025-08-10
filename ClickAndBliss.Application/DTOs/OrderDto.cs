using System.ComponentModel.DataAnnotations;

namespace ClickAndBliss.Application.DTOs;

public class OrderDto
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public DateTime OrderDate { get; set; }
    
    public string Status { get; set; } = string.Empty;
    
    public string PaymentMethod { get; set; } = string.Empty;
    
    public string DeliveryAddress { get; set; } = string.Empty;
    
    public decimal TotalAmount { get; set; }
    
    public string? Comment { get; set; }
    
    public DateTime? ShippedDate { get; set; }
    
    public DateTime? DeliveredDate { get; set; }
    
    public List<OrderItemDto> OrderItems { get; set; } = new();
    
    // Добавляем недостающие свойства
    public List<OrderItemDto> Items => OrderItems;
    public string DeliveryMethod { get; set; } = "Курьер";
}

public class OrderItemDto
{
    public int Id { get; set; }
    
    public int OrderId { get; set; }
    
    public int ProductId { get; set; }
    
    public int Quantity { get; set; }
    
    public decimal UnitPrice { get; set; }
    
    public decimal TotalPrice { get; set; }
    
    public ProductDto? Product { get; set; }
    
    // Добавляем недостающие свойства
    public string ProductName => Product?.Name ?? string.Empty;
    public string ProductImageUrl => Product?.ImageUrl ?? string.Empty;
}

public class CreateOrderDto
{
    [Required(ErrorMessage = "Способ оплаты обязателен")]
    public string PaymentMethod { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Адрес доставки обязателен")]
    public string DeliveryAddress { get; set; } = string.Empty;
    
    public string? Comment { get; set; }
    
    [Required]
    public List<CreateOrderItemDto> OrderItems { get; set; } = new();
}

public class CreateOrderItemDto
{
    [Required]
    public int ProductId { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
