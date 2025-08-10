using System.ComponentModel.DataAnnotations;

namespace ClickAndBliss.Application.DTOs;

public class CreateProductDto
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
    
    [StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;
    
    [Required]
    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string Brand { get; set; } = string.Empty;
    
    // Добавляем недостающее свойство
    public string Currency { get; set; } = "₽";
}
