using ePizzaHub.Services.Configuration;
using ePizzaHub.Services.Implementations;
using ePizzaHub.Services.Interfaces;
using ePizzaHub.WebUI.Configuration;
using ePizzaHub.Repositories;
using ePizzaHub.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ePizzaHub.WebUI
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            Env = env;
        }
        IWebHostEnvironment Env { get; }
        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureRepositories.AddServices(services, Configuration);
            ConfigureDependencies.AddServices(services);
            var builder = services.AddControllersWithViews();
#if DEBUG
            if (Env.IsDevelopment())
            {
                builder.AddRazorRuntimeCompilation();
            }
#endif

           
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Ensure database is created and seed data
            using (var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>();
                var roleManager = serviceScope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
                var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<User>>();
                
                context.Database.EnsureCreated();
                
                // Seed roles if they don't exist
                try
                {
                    if (!roleManager.RoleExistsAsync("Admin").Result)
                    {
                        var adminRole = new Role { Name = "Admin", NormalizedName = "ADMIN" };
                        var adminResult = roleManager.CreateAsync(adminRole).Result;
                        if (!adminResult.Succeeded)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to create Admin role: {string.Join(", ", adminResult.Errors.Select(e => e.Description))}");
                        }
                    }
                    
                    if (!roleManager.RoleExistsAsync("User").Result)
                    {
                        var userRole = new Role { Name = "User", NormalizedName = "USER" };
                        var userResult = roleManager.CreateAsync(userRole).Result;
                        if (!userResult.Succeeded)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to create User role: {string.Join(", ", userResult.Errors.Select(e => e.Description))}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error seeding roles: {ex.Message}");
                }
                
                // Seed admin user if it doesn't exist
                try
                {
                    string adminEmail = "admin@pizzahub.com";
                    string adminPassword = "Admin@123";
                    
                    if (userManager.FindByEmailAsync(adminEmail).Result == null)
                    {
                        var adminUser = new User
                        {
                            UserName = adminEmail,
                            Email = adminEmail,
                            EmailConfirmed = true,
                            PhoneNumberConfirmed = true,
                            Name = "Admin User"
                        };
                        
                        var result = userManager.CreateAsync(adminUser, adminPassword).Result;
                        if (result.Succeeded)
                        {
                            var roleResult = userManager.AddToRoleAsync(adminUser, "Admin").Result;
                            if (!roleResult.Succeeded)
                            {
                                System.Diagnostics.Debug.WriteLine($"Failed to assign Admin role to admin user: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("Admin user created successfully!");
                                System.Diagnostics.Debug.WriteLine($"Email: {adminEmail}");
                                System.Diagnostics.Debug.WriteLine($"Password: {adminPassword}");
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Admin user already exists!");
                        System.Diagnostics.Debug.WriteLine($"Email: {adminEmail}");
                        System.Diagnostics.Debug.WriteLine($"Password: {adminPassword}");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error seeding admin user: {ex.Message}");
                }
                
                // Seed Categories and ItemTypes if they don't exist
                try
                {
                    if (!context.Categories.Any())
                    {
                        context.Categories.AddRange(new List<Category>
                        {
                            new Category { Id = 1, Name = "Pizza", Description = "Pizza" },
                            new Category { Id = 2, Name = "Dessert", Description = "Dessert" },
                            new Category { Id = 3, Name = "Beverages", Description = "Beverages" }
                        });
                        context.SaveChanges();
                    }
                    
                    if (!context.ItemTypes.Any())
                    {
                        context.ItemTypes.AddRange(new List<ItemType>
                        {
                            new ItemType { Id = 1, Name = "Veg" },
                            new ItemType { Id = 2, Name = "NonVeg" }
                        });
                        context.SaveChanges();
                    }
                    
                    // Clear existing items and seed new ones with updated image names
                    try
                    {
                        var existingItems = context.Items.ToList();
                        if (existingItems.Any())
                        {
                            // Delete all existing items
                            context.Items.RemoveRange(existingItems);
                            context.SaveChanges();
                            System.Diagnostics.Debug.WriteLine("Cleared existing items from database");
                        }
                        
                        // Seed sample items with correct image file names
                        var newItems = new List<Item>
                        {
                            // Pizzas - matching image file names
                            new Item { Name = "Margherita Pizza", Description = "Classic Italian pizza with fresh tomato sauce, mozzarella cheese, and aromatic basil leaves", UnitPrice = 299, CategoryId = 1, ItemTypeId = 1, ImageUrl = "/images/Margherita Pizza.webp" },
                            new Item { Name = "Veggie Loaded Pizza", Description = "Delicious vegetarian pizza loaded with fresh vegetables, bell peppers, onions, mushrooms, and cheese", UnitPrice = 379, CategoryId = 1, ItemTypeId = 1, ImageUrl = "/images/Veggie Loaded Pizza.webp" },
                            new Item { Name = "Chicken BBQ Pizza", Description = "Tender grilled chicken pieces with smoky BBQ sauce, red onions, and mozzarella cheese", UnitPrice = 399, CategoryId = 1, ItemTypeId = 2, ImageUrl = "/images/Chicken BBQ Pizza.webp" },
                            new Item { Name = "Chicken Sausage Pizza", Description = "Spicy chicken sausage with bell peppers, onions, and melted cheese on a crispy crust", UnitPrice = 429, CategoryId = 1, ItemTypeId = 2, ImageUrl = "/images/Chicken Sausage Pizza.webp" },
                            
                            // Desserts - matching image file names
                            new Item { Name = "Ice Cream Sundae", Description = "Creamy vanilla ice cream topped with rich chocolate sauce, nuts, and a cherry", UnitPrice = 179, CategoryId = 2, ItemTypeId = 1, ImageUrl = "/images/Ice Cream Sundae.webp" },
                            new Item { Name = "Choco Lava Cake", Description = "Warm chocolate cake with a molten chocolate center, served with vanilla ice cream", UnitPrice = 199, CategoryId = 2, ItemTypeId = 1, ImageUrl = "/images/Choco Lava Cake.webp" },
                            new Item { Name = "Red Velvet Cheesecake", Description = "Decadent red velvet cake layered with creamy cheesecake and topped with cream cheese frosting", UnitPrice = 249, CategoryId = 2, ItemTypeId = 1, ImageUrl = "/images/Red Velvet Cheesecake.webp" },
                            
                            // Beverages - matching image file names
                            new Item { Name = "Pepsi", Description = "Refreshing carbonated cola drink, perfect to quench your thirst", UnitPrice = 49, CategoryId = 3, ItemTypeId = 1, ImageUrl = "/images/Pepsi.webp" },
                            new Item { Name = "Mirinda", Description = "Zesty orange-flavored carbonated soft drink, cool and refreshing", UnitPrice = 49, CategoryId = 3, ItemTypeId = 1, ImageUrl = "/images/Mirinda.webp" },
                            new Item { Name = "7 Up!", Description = "Crisp and clear lemon-lime flavored carbonated soft drink", UnitPrice = 49, CategoryId = 3, ItemTypeId = 1, ImageUrl = "/images/7 Up!.webp" }
                        };
                        
                        context.Items.AddRange(newItems);
                        context.SaveChanges();
                        System.Diagnostics.Debug.WriteLine($"Successfully seeded {newItems.Count} menu items with updated image names");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error updating items: {ex.Message}");
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error seeding categories/item types/items: {ex.Message}");
                }
            }

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication(); //access user info
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                   name: "areas",
                   pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
                 );

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
