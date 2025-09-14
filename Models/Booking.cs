using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRentalSystem.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        
        public int CustomerID { get; set; }
        
        public int CarID { get; set; }
        
        [Required]
        [DataType(DataType.Date)]
        public DateTime PickupDate { get; set; }
        
        [Required]
        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalCost { get; set; }
        
        public virtual User Customer { get; set; } = null!;
        public virtual Car Car { get; set; } = null!;
    }
}