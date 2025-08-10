using System.ComponentModel.DataAnnotations;

namespace ClickAndBliss.Domain.Entities
{
    public class ProductReview
    {
        public int Id { get; set; }
        
        public int ProductId { get; set; }
        
        public int UserId { get; set; }
        
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        
        [StringLength(1000)]
        public string? Comment { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Навигационные свойства
        public virtual Product Product { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
