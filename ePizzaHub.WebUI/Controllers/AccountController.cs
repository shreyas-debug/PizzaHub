using ePizzaHub.Entities;
using ePizzaHub.Services.Interfaces;
using ePizzaHub.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ePizzaHub.WebUI.Controllers
{
    public class AccountController : Controller
    {
        IAuthenticationService _authService;
        ICartService _cartService;
        public AccountController(IAuthenticationService authService, ICartService cartService)
        {
            _authService = authService;
            _cartService = cartService;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                var user = _authService.AuthenticateUser(model.Email, model.Password);
                if (user != null)
                {
                    if (!String.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        return Redirect(returnUrl);

                    if (user.Roles != null && user.Roles.Contains("Admin"))
                    {
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                    }
                    else
                    {
                        // Regular users are redirected to home page
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                }
            }
            return View();
        }
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(UserModel model)
        {
            if (ModelState.IsValid)
            {
                User user = new User
                {
                    Name = model.Name,
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber
                };
                string errorMessage = _authService.CreateUser(user, model.Password);
                if (string.IsNullOrEmpty(errorMessage))
                {
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", errorMessage);
                }
            }
            return View();
        }

        public async Task<IActionResult> LogOut()
        {
            // Clear cart before logout
            string cartIdCookie = Request.Cookies["CId"];
            if (!string.IsNullOrEmpty(cartIdCookie) && Guid.TryParse(cartIdCookie, out Guid cartId))
            {
                _cartService.ClearCart(cartId);
            }
            
            // Clear the cart cookie
            Response.Cookies.Delete("CId");
            
            await _authService.SignOut();
            return RedirectToAction("LogOutComplete");
        }

        public IActionResult LogOutComplete()
        {
            return View();
        }
        public IActionResult Unauthorize()
        {
            return View();
        }
    }
}
