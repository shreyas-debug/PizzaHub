using ePizzaHub.Entities;
using ePizzaHub.Repositories.Models;
using ePizzaHub.Services.Interfaces;
using ePizzaHub.WebUI.Helpers;
using ePizzaHub.WebUI.Interfaces;
using ePizzaHub.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;

namespace ePizzaHub.WebUI.Controllers
{
    public class PaymentController : BaseController
    {
        ICartService _cartService;
        IOrderService _orderService;
        Guid CartId
        {
            get
            {
                Guid Id;
                string CId = Request.Cookies["CId"];
                if (string.IsNullOrEmpty(CId))
                {
                    Id = Guid.NewGuid();
                    Response.Cookies.Append("CId", Id.ToString());
                }
                else
                {
                    Id = Guid.Parse(CId);
                }
                return Id;
            }
        }

        public PaymentController(ICartService cartService, IOrderService orderService, IUserAccessor userAccessor) : base(userAccessor)
        {
            _cartService = cartService;
            _orderService = orderService;
        }

        public IActionResult Index()
        {
            // Get cart from TempData or load it
            CartModel cart = TempData.Get<CartModel>("Cart");
            if (cart == null)
            {
                cart = _cartService.GetCartDetails(CartId);
                if (cart == null)
                {
                    return RedirectToAction("Index", "Cart");
                }
            }

            // Get address from TempData
            Address address = TempData.Get<Address>("Address");
            if (address == null)
            {
                return RedirectToAction("CheckOut", "Cart");
            }

            // Create payment model (simplified, no Razorpay)
            var paymentModel = new PaymentModel
            {
                Cart = cart,
                GrandTotal = cart.GrandTotal,
                Currency = "INR",
                Name = "ePizza Hub",
                Description = $"Order for {cart.Items.Count} item(s)"
            };

            // Store in TempData for PayNow action
            TempData.Set("Cart", cart);
            TempData.Set("Address", address);

            return View(paymentModel);
        }

        [HttpPost]
        public IActionResult PayNow()
        {
            // Get cart and address from TempData
            CartModel cart = TempData.Get<CartModel>("Cart");
            Address address = TempData.Get<Address>("Address");

            if (cart == null || cart.Items == null || cart.Items.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            if (address == null)
            {
                return RedirectToAction("CheckOut", "Cart");
            }

            if (CurrentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Generate order and payment IDs
                string orderId = Guid.NewGuid().ToString();
                string paymentId = Guid.NewGuid().ToString();

                // Create the order
                int result = _orderService.PlaceOrder(CurrentUser.Id, orderId, paymentId, cart, address, CurrentUser.Email);

                if (result > 0)
                {
                    // Clear the cart after successful order
                    _cartService.ClearCart(cart.Id);
                    
                    // Clear the cart cookie to create a new cart for next time
                    Response.Cookies.Delete("CId");
                    
                    // Redirect to order confirmation
                    return RedirectToAction("OrderConfirmed", new { orderId = orderId });
                }
                else
                {
                    TempData["Error"] = "Failed to place order. Please try again.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while placing your order. Please try again.";
                return RedirectToAction("Index");
            }
        }

        public IActionResult OrderConfirmed(string orderId)
        {
            if (CurrentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var order = _orderService.GetOrderDetails(orderId);
            if (order == null || order.UserId != CurrentUser.Id)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(order);
        }
    }
}
