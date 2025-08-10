using System.ComponentModel.DataAnnotations;

namespace ClickAndBliss.Domain.Entities
{
    public class ShoppingCartItem
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Навигационные свойства
        public virtual User User { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}
