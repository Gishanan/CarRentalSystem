# Car Rental System

A comprehensive Car Rental Management System built with ASP.NET MVC, Entity Framework Core, and SQL Server. This system provides role-based access for both administrators and customers with complete car management and booking functionality.

## 🚗 Features

### Admin Features
- **Dashboard**: View system statistics (total cars, available cars, total bookings)
- **Car Management**: Complete CRUD operations for vehicle inventory
- **Booking Overview**: Monitor all customer bookings and revenue
- **Role-based Access**: Secure admin-only sections

### Customer Features
- **User Registration & Login**: Secure account management
- **Car Browsing**: View available vehicles with images and details
- **Booking System**: Reserve cars with date selection and cost calculation
- **Booking History**: Track personal rental history and expenses

## 🛠️ Technology Stack

- **Backend**: ASP.NET MVC (.NET 8)
- **Database**: Entity Framework Core with SQL Server
- **Frontend**: Razor Pages with Bootstrap 5
- **Authentication**: Session-based authentication
- **Validation**: Server-side and client-side validation

## 📋 Requirements

- .NET 8 SDK or later
- SQL Server Express LocalDB (included with Visual Studio)
- Visual Studio 2022 or VS Code

## ⚡ Quick Start

### 1. Clone and Setup
```bash
# Navigate to project directory
cd CarRentalSystem

# Restore NuGet packages
dotnet restore
```

### 2. Database Setup
The database is automatically created and seeded when the application runs for the first time.

**Connection String** (in `appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CarRentalDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### 3. Run the Application
```bash
# Build and run
dotnet build
dotnet run
```

### 4. Access the Application
- **URL**: `https://localhost:5001` or `http://localhost:5000`
- **Admin Login**: Username: `admin`, Password: `admin123`
- **Customer**: Register a new account

## 💾 Database Schema

### Tables Structure

#### Users Table
- `UserID` (int, Primary Key, Auto-generated)
- `Username` (varchar(50), Required, Unique)
- `Password` (varchar(50), Required)
- `Role` (varchar(20), Required) - "Admin" or "Customer"

#### Cars Table
- `CarID` (int, Primary Key, Auto-generated)
- `CarName` (varchar(100), Required) - Car make and model
- `CarModel` (varchar(50), Required) - Model year
- `ImageUrl` (varchar(200), Optional) - Car image URL
- `IsAvailable` (bit, Required) - Availability status

#### Bookings Table
- `BookingID` (int, Primary Key, Auto-generated)
- `CustomerID` (int, Foreign Key to Users)
- `CarID` (int, Foreign Key to Cars)
- `PickupDate` (date, Required)
- `ReturnDate` (date, Required)
- `TotalCost` (decimal(10,2), Required)

### Sample Data
The system includes 15 pre-seeded cars with diverse models and years:
- Honda Civic 2024
- Toyota Camry 2024
- BMW X5 2024
- Mercedes-Benz C-Class 2023
- Tesla Model 3 2024
- Ford Mustang 2023
- And 9 more vehicles...

## 🔐 Authentication & Authorization

### Default Accounts
- **Admin Account**: 
  - Username: `admin`
  - Password: `admin123`
  - Role: Admin

### Session Management
- User sessions are maintained for 30 minutes
- Role-based access control
- Automatic redirection for unauthorized access

## 🎯 Feature Verification

### ✅ Car Management (Admin Only)
**Data Fields:**
- ✅ Car ID: Auto-generated unique identifier
- ✅ Car Name: Make and model (100 character limit)
- ✅ Car Model: Model year (50 character limit)
- ✅ Image URL: Web image link (200 character limit)
- ✅ Availability: Boolean status

**Features:**
- ✅ Add new cars with all required fields
- ✅ View cars table with color-coded availability badges (Green=Available, Red=Booked)
- ✅ Edit existing car details
- ✅ Delete cars from system
- ✅ Customers can view read-only available cars list

### ✅ Booking Module
**Data Fields:**
- ✅ Booking ID: Auto-generated unique identifier
- ✅ Customer ID: Links to specific customer
- ✅ Car ID: Links to specific car
- ✅ Pickup Date: Customer pickup date
- ✅ Return Date: Customer return date
- ✅ Total Cost: Calculated cost ($50/day, decimal storage)

**Features:**
- ✅ Select available car and specify dates
- ✅ Real-time cost calculation before confirmation
- ✅ Booking confirmation saves and marks car unavailable
- ✅ Customer booking history with all required columns
- ✅ Admin view of all bookings with customer and car details

**Validations:**
- ✅ Pickup date must be today or later
- ✅ Return date must be after pickup date
- ✅ Only available cars can be booked
- ✅ Accurate cost calculation ($50/day)

### ✅ Dashboard Features
**Admin Dashboard:**
- ✅ System statistics (total cars, available cars, total bookings)
- ✅ Navigation links to car management and booking overview

**Customer Dashboard:**
- ✅ Welcome message with username
- ✅ Links to browse cars, make bookings, view history

## 🚀 Deployment

### Local Development
```bash
dotnet run --launch-profile https
```

### Production Deployment
1. Update connection string in `appsettings.json`
2. Publish the application:
```bash
dotnet publish -c Release -o ./publish
```

## 📊 Business Rules

- **Daily Rental Rate**: $50.00 per day
- **Minimum Rental**: 1 day
- **Advance Booking**: Required (today or future dates)
- **Car Availability**: Automatically managed upon booking

## 🛡️ Security Features

- Session-based authentication
- Role-based authorization
- Input validation and sanitization
- Protected routes for admin functions
- CSRF protection through Anti-forgery tokens

## 🐛 Troubleshooting

### Database Issues
```bash
# If database doesn't create automatically:
dotnet ef database update

# To recreate database:
dotnet ef database drop
dotnet ef database update
```

### Common Issues
- **"Database not found"**: Ensure SQL Server LocalDB is installed
- **"Access Denied"**: Check Windows authentication for LocalDB
- **"Port already in use"**: Change ports in `launchSettings.json`

## 📝 API Endpoints

### Authentication
- `GET /Account/Login` - Login page
- `POST /Account/Login` - Process login
- `GET /Account/Register` - Registration page
- `POST /Account/Register` - Process registration
- `GET /Account/Logout` - Logout user

### Admin Routes
- `GET /Admin/Index` - Admin dashboard
- `GET /Admin/Cars` - Car management
- `GET/POST /Admin/AddCar` - Add new car
- `GET/POST /Admin/EditCar/{id}` - Edit car
- `GET /Admin/DeleteCar/{id}` - Delete car
- `GET /Admin/Bookings` - View all bookings

### Customer Routes
- `GET /Customer/Index` - Customer dashboard
- `GET /Customer/Cars` - Browse available cars
- `GET/POST /Customer/BookCar/{id}` - Book a car
- `GET /Customer/MyBookings` - View booking history

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

---

**Need help?** Check the troubleshooting section or create an issue in the repository.