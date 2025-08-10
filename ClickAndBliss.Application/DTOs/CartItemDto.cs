namespace ClickAndBliss.Application.DTOs;

public class CartItemDto
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public int ProductId { get; set; }
    
    public string ProductName { get; set; } = string.Empty;
    
    public string ProductImageUrl { get; set; } = string.Empty;
    
    public decimal UnitPrice { get; set; }
    
    public int Quantity { get; set; }
    
    public decimal TotalPrice => UnitPrice * Quantity;
}

public class AddToCartDto
{
    public int ProductId { get; set; }
    
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    public int CartItemId { get; set; }
    
    public int Quantity { get; set; }
}
