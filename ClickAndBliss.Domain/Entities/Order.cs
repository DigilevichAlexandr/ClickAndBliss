using System.ComponentModel.DataAnnotations;

namespace ClickAndBliss.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        
        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";
        
        [Required]
        [StringLength(100)]
        public string PaymentMethod { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string DeliveryAddress { get; set; } = string.Empty;
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }
        
        [StringLength(1000)]
        public string? Comment { get; set; }
        
        public DateTime? ShippedDate { get; set; }
        
        public DateTime? DeliveredDate { get; set; }
        
        // Навигационные свойства
        public virtual User User { get; set; } = null!;
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        
        // Добавляем недостающие свойства
        public ICollection<OrderItem> Items => OrderItems;
        public string DeliveryMethod { get; set; } = "Курьер";
    }
}
