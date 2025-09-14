using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Models
{
    public class Car
    {
        public int CarID { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CarName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string CarModel { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string ImageUrl { get; set; } = string.Empty;
        
        public bool IsAvailable { get; set; } = true;
        
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}