# PizzaHub - Online Pizza Ordering System

A full-stack .NET Core web application for online pizza ordering with admin and user roles, shopping cart functionality, and order management.

## 🚀 Features

- **User Authentication & Authorization**
  - User registration and login
  - Role-based access control (Admin and User roles)
  - Secure password hashing with ASP.NET Core Identity

- **Menu Management**
  - Browse pizzas, desserts, and beverages
  - Filter by category and item type (Veg/NonVeg)
  - Detailed item descriptions and images

- **Shopping Cart**
  - Add items to cart
  - Update quantities
  - Remove items
  - Real-time cart total calculation

- **Order Management**
  - Place orders with delivery address
  - View order history
  - Order confirmation with detailed breakdown
  - Admin dashboard for order management

- **Admin Features**
  - Admin-only dashboard
  - View all orders
  - Order details and management

## 🛠️ Technology Stack

- **Backend**: .NET 8.0
- **Frontend**: ASP.NET Core MVC with Razor Views
- **Database**: SQLite
- **ORM**: Entity Framework Core 8.0
- **Authentication**: ASP.NET Core Identity
- **UI Framework**: Bootstrap

## 📋 Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code (optional)
- Git (for cloning)

## 🔧 Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/shreyas-debug/PizzaHub.git
   cd PizzaHub
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore ePizzaHub.sln
   ```

3. **Run the application**
   ```bash
   cd ePizzaHub.WebUI
   dotnet run
   ```

4. **Access the application**
   - Open your browser and navigate to the URL shown in the terminal (typically `http://localhost:5000` or `https://localhost:5001`)

## 📁 Project Structure

```
PizzaHub/
├── ePizzaHub.Entities/          # Domain entities
├── ePizzaHub.Repositories/      # Data access layer
├── ePizzaHub.Services/          # Business logic layer
├── ePizzaHub.WebUI/            # Web application (MVC)
│   ├── Areas/
│   │   ├── Admin/              # Admin area
│   │   └── User/               # User area
│   ├── Controllers/            # MVC controllers
│   ├── Views/                  # Razor views
│   └── wwwroot/                # Static files (CSS, JS, images)
└── ePizzaHub.sln               # Solution file
```

## 🗄️ Database

The application uses SQLite database (`PizzaHub.db`) which is automatically created on first run. The database includes:

- **Users & Roles**: Admin and User roles with default admin user
- **Categories**: Pizza, Dessert, Beverage
- **Item Types**: Veg, NonVeg
- **Sample Menu Items**: Pre-seeded with 10 items

### Database Seeding

On application startup, the following data is automatically seeded:
- Admin and User roles
- Default admin user
- Categories (Pizza, Dessert, Beverage)
- Item Types (Veg, NonVeg)
- Sample menu items with images

## 🎯 Key Functionality

### For Users
1. **Sign Up**: Create a new account
2. **Login**: Access your account
3. **Browse Menu**: View available items
4. **Add to Cart**: Select items and quantities
5. **Checkout**: Enter delivery address
6. **Place Order**: Confirm and place order
7. **View Orders**: Check order history

### For Admins
1. **Login**: Use admin credentials
2. **Dashboard**: View all orders
3. **Order Details**: View detailed order information
4. **Manage Orders**: Track and manage customer orders

## 🔐 Security Features

- Password hashing with ASP.NET Core Identity
- Role-based authorization
- Secure authentication cookies
- SQL injection protection via EF Core
- XSS protection via Razor encoding

## 📝 Recent Updates

- ✅ Upgraded from .NET 5.0 to .NET 8.0
- ✅ Migrated from SQL Server LocalDB to SQLite
- ✅ Fixed SQLite compatibility issues (removed SQL APPLY operations)
- ✅ Implemented cart clearing after order placement
- ✅ Removed Razorpay integration (simplified payment flow)
- ✅ Enhanced order display with full details
- ✅ Admin-only dashboard access
- ✅ Updated menu items with correct image names
- ✅ Improved error handling and user feedback

## 🐛 Troubleshooting

### Database Issues
- If you encounter database errors, delete `PizzaHub.db` and restart the application
- The database will be recreated automatically with seeded data

### Build Errors
- Ensure .NET 8.0 SDK is installed
- Run `dotnet restore` to restore all NuGet packages
- Check that all project references are correct

### Port Already in Use
- Stop any running instances of the application
- Use a different port by modifying `launchSettings.json`

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is open source and available under the MIT License.

## 👨‍💻 Author

**Shreyas Debug**
- GitHub: [@shreyas-debug](https://github.com/shreyas-debug)

## 🙏 Acknowledgments

- Built with ASP.NET Core
- UI components from Bootstrap
- Icons and images from various sources

---

**Note**: This is a learning project. For production use, consider implementing additional security measures, payment gateway integration, and comprehensive error handling.

