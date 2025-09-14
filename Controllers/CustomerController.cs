using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Data;
using CarRentalSystem.Models;
using CarRentalSystem.Models.ViewModels;

namespace CarRentalSystem.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            if (!IsCustomer())
                return RedirectToAction("Login", "Account");
            
            var username = HttpContext.Session.GetString("Username");
            ViewBag.Username = username;
            
            return View();
        }
        
        public IActionResult Cars()
        {
            if (!IsCustomer())
                return RedirectToAction("Login", "Account");
            
            var availableCars = _context.Cars.Where(c => c.IsAvailable).ToList();
            return View(availableCars);
        }
        
        [HttpGet]
        public IActionResult BookCar(int id)
        {
            if (!IsCustomer())
                return RedirectToAction("Login", "Account");
            
            var car = _context.Cars.Find(id);
            if (car == null || !car.IsAvailable)
                return NotFound();
            
            var model = new BookingViewModel
            {
                CarID = car.CarID,
                CarName = car.CarName,
                CarModel = car.CarModel,
                ImageUrl = car.ImageUrl,
                PickupDate = DateTime.Today.AddDays(1),
                ReturnDate = DateTime.Today.AddDays(2)
            };
            
            return View(model);
        }
        
        [HttpPost]
        public IActionResult BookCar(BookingViewModel model)
        {
            if (!IsCustomer())
                return RedirectToAction("Login", "Account");
            
            // Validate dates
            if (model.PickupDate < DateTime.Today)
            {
                ModelState.AddModelError("PickupDate", "Pickup date must be today or later.");
            }
            
            if (model.ReturnDate <= model.PickupDate)
            {
                ModelState.AddModelError("ReturnDate", "Return date must be after pickup date.");
            }
            
            var car = _context.Cars.Find(model.CarID);
            if (car == null || !car.IsAvailable)
            {
                ModelState.AddModelError("", "Car is no longer available.");
            }
            
            if (ModelState.IsValid)
            {
                var days = (model.ReturnDate - model.PickupDate).Days;
                var totalCost = days * model.DailyRate;
                
                var booking = new Booking
                {
                    CustomerID = HttpContext.Session.GetInt32("UserID")!.Value,
                    CarID = model.CarID,
                    PickupDate = model.PickupDate,
                    ReturnDate = model.ReturnDate,
                    TotalCost = totalCost
                };
                
                _context.Bookings.Add(booking);
                car!.IsAvailable = false;
                _context.SaveChanges();
                
                TempData["SuccessMessage"] = "Car booked successfully!";
                return RedirectToAction("MyBookings");
            }
            
            // Reload car data if validation fails
            model.CarName = car?.CarName ?? "";
            model.CarModel = car?.CarModel ?? "";
            model.ImageUrl = car?.ImageUrl ?? "";
            
            return View(model);
        }
        
        public IActionResult MyBookings()
        {
            if (!IsCustomer())
                return RedirectToAction("Login", "Account");
            
            var userId = HttpContext.Session.GetInt32("UserID")!.Value;
            var bookings = _context.Bookings
                .Include(b => b.Car)
                .Where(b => b.CustomerID == userId)
                .OrderByDescending(b => b.BookingID)
                .ToList();
            
            return View(bookings);
        }
        
        private bool IsCustomer()
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            return userId.HasValue;
        }

        [HttpGet]
        public IActionResult SearchCars(string query)
        {
            if (!IsCustomer())
                return RedirectToAction("Login", "Account");

            var cars = string.IsNullOrWhiteSpace(query)
                ? _context.Cars.Where(c => c.IsAvailable).ToList()
                : _context.Cars.Where(c => c.IsAvailable &&
                                           (c.CarName.Contains(query) || c.CarModel.Contains(query)))
                               .ToList();

            return View("Cars", cars);
        }
    }
}