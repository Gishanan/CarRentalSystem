using Microsoft.AspNetCore.Mvc;
using CarRentalSystem.Data;
using CarRentalSystem.Models;
using CarRentalSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace CarRentalSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(ApplicationDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Clear any existing session
            HttpContext.Session?.Clear();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            _logger.LogInformation("Login attempt for username: {Username}", model.Username);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for login");
                return View(model);
            }

            try
            {
                // Use async database operations
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == model.Username && u.Password == model.Password);

                if (user != null)
                {
                    _logger.LogInformation("User found: {Username}, Role: {Role}", user.Username, user.Role);

                    // Check if session is available
                    if (HttpContext.Session == null)
                    {
                        _logger.LogError("Session is not configured");
                        ModelState.AddModelError("", "Session configuration error. Please contact administrator.");
                        return View(model);
                    }

                    // Set session values
                    HttpContext.Session.SetInt32("UserID", user.UserID);
                    HttpContext.Session.SetString("Username", user.Username);
                    HttpContext.Session.SetString("Role", user.Role);

                    _logger.LogInformation("Session set for user: {Username}, UserID: {UserID}, Role: {Role}",
                        user.Username, user.UserID, user.Role);

                    // Test if session values are actually set
                    var testUserId = HttpContext.Session.GetInt32("UserID");
                    var testRole = HttpContext.Session.GetString("Role");
                    _logger.LogInformation("Session verification - UserID: {UserID}, Role: {Role}", testUserId, testRole);

                    if (user.Role == "Admin")
                    {
                        _logger.LogInformation("Redirecting to Admin/Index");
                        return RedirectToAction("Index", "Admin");
                    }
                    else
                    {
                        _logger.LogInformation("Redirecting to Customer/Index");
                        return RedirectToAction("Index", "Customer");
                    }
                }

                _logger.LogWarning("Invalid login attempt for username: {Username}", model.Username);
                ModelState.AddModelError("", "Invalid username or password.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for username: {Username}", model.Username);
                ModelState.AddModelError("", "An error occurred during login. Please try again.");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Check if username already exists
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == model.Username);

                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Username already exists.");
                    return View(model);
                }

                var user = new User
                {
                    Username = model.Username,
                    Password = model.Password, // NOTE: This should be hashed in production!
                    Role = "Customer"
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();   

                TempData["SuccessMessage"] = "Registration successful. Please log in.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for username: {Username}", model.Username);
                ModelState.AddModelError("", "An error occurred during registration. Please try again.");
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session?.Clear();
            return RedirectToAction("Login");
        }
    }
}
        //public void ConfigureServices(IServiceCollection services)
        //{
        //    services.AddDbContext<ApplicationDbContext>(options =>
        //        options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

//    services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//        .AddEntityFrameworkStores<ApplicationDbContext>();

//    services.AddMvc();

//    services.AddAuthentication()
//        .AddGoogle(options =>
//        {
//            options.ClientId = Configuration["Authentication:Google:ClientId"];
//            options.ClientSecret = Configuration["Authentication:Google:ClientSecret"];
//        })
//        .AddFacebook(options =>
//        {
//            options.AppId = Configuration["Authentication:Facebook:AppId"];
//            options.AppSecret = Configuration["Authentication:Facebook:AppSecret"];
//        });
//    public class Startup
//{
//    private readonly IConfiguration Configuration; // Property to hold IConfiguration

//    public Startup(IConfiguration configuration)
//    {
//        Configuration = configuration; // Inject IConfiguration
//    }

//    public void ConfigureServices(IServiceCollection services)
//    {
//        // Configure Entity Framework with SQL Server
//        services.AddDbContext<ApplicationDbContext>(options =>
//            options.UseSqlServer(
//                Configuration.GetConnectionString("DefaultConnection")));

//        // Configure ASP.NET Core Identity
//        services.AddDefaultIdentity<IdentityUser>(options =>
//            options.SignIn.RequireConfirmedAccount = true)
//            .AddEntityFrameworkStores<ApplicationDbContext>();

//        // Configure MVC
//        services.AddControllersWithViews();
//    }

//    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
//    {
//        if (env.IsDevelopment())
//        {
//            app.UseDeveloperExceptionPage();
//        }

//        app.UseStaticFiles();
//        app.UseRouting();
//        app.UseAuthentication(); // Must come before UseAuthorization
//        app.UseAuthorization();

//        app.UseEndpoints(endpoints =>
//        {
//            endpoints.MapControllerRoute(
//                name: "default",
//                pattern: "{controller=Home}/{action=Index}/{id?}");
//            endpoints.MapRazorPages(); // For Identity UI
//        });
//    }
//}




















