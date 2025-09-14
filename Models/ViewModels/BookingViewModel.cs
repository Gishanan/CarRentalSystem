using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Models.ViewModels
{
    public class BookingViewModel
    {
        public int CarID { get; set; }
        public string CarName { get; set; } = string.Empty;
        public string CarModel { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Pickup Date")]
        public DateTime PickupDate { get; set; }
        
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Return Date")]
        public DateTime ReturnDate { get; set; }
        
        [Display(Name = "Total Cost")]
        public decimal TotalCost { get; set; }
        
        public int DaysRented { get; set; }
        public decimal DailyRate { get; set; } = 50; // $50 per day
    }
}