using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Data;
using CarRentalSystem.Models;

namespace CarRentalSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            
            var totalCars = _context.Cars.Count();
            var availableCars = _context.Cars.Count(c => c.IsAvailable);
            var totalBookings = _context.Bookings.Count();
            
            ViewBag.TotalCars = totalCars;
            ViewBag.AvailableCars = availableCars;
            ViewBag.TotalBookings = totalBookings;
            
            return View();
        }
        
        public IActionResult Cars()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            
            var cars = _context.Cars.ToList();
            return View(cars);
        }
        
        [HttpGet]
        public IActionResult AddCar()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            
            return View();
        }
        
        [HttpPost]
        public IActionResult AddCar(Car car)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                _context.Cars.Add(car);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Car added successfully.";
                return RedirectToAction("Cars");
            }
            
            return View(car);
        }
        
        [HttpGet]
        public IActionResult EditCar(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            
            var car = _context.Cars.Find(id);
            if (car == null)
                return NotFound();
            
            return View(car);
        }
        
        [HttpPost]
        public IActionResult EditCar(Car car)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                _context.Cars.Update(car);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Car updated successfully.";
                return RedirectToAction("Cars");
            }
            
            return View(car);
        }
        
        public IActionResult DeleteCar(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            
            var car = _context.Cars.Find(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Car deleted successfully.";
            }
            
            return RedirectToAction("Cars");
        }
        
        public IActionResult Bookings()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            
            var bookings = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Car)
                .OrderByDescending(b => b.BookingID)
                .ToList();
            
            return View(bookings);
        }
        
        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin";
        }


    }
}