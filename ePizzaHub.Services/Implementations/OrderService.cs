using ePizzaHub.Entities;
using ePizzaHub.Repositories.Interfaces;
using ePizzaHub.Repositories.Models;
using ePizzaHub.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePizzaHub.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        public OrderService(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public OrderModel GetOrderDetails(string OrderId)
        {
            var model = _orderRepo.GetOrderDetails(OrderId);
            if (model != null && model.Items.Count > 0)
            {
                decimal subTotal = 0;
                foreach (var item in model.Items)
                {
                    item.Total = item.UnitPrice * item.Quantity;
                    subTotal += item.Total;
                }
                model.Total = subTotal;
                //5% tax
                model.Tax = Math.Round((model.Total * 5) / 100, 2);
                model.GrandTotal = model.Tax + model.Total;
            }
            return model;
        }

        public PagingListModel<OrderModel> GetOrderList(int page = 1, int pageSize = 10)
        {
            return _orderRepo.GetOrderList(page, pageSize);
        }

        public IEnumerable<OrderModel> GetUserOrders(int UserId)
        {
            var orders = _orderRepo.GetUserOrders(UserId);
            var orderModels = new List<OrderModel>();
            
            foreach (var order in orders)
            {
                var orderModel = _orderRepo.GetOrderDetails(order.Id);
                if (orderModel != null)
                {
                    // Address details are already set in GetOrderDetails
                    orderModels.Add(orderModel);
                }
            }
            
            return orderModels.OrderByDescending(o => o.CreatedDate);
        }

        public int PlaceOrder(int userId, string orderId, string paymentId, CartModel cart, Address address, string userEmail = "")
        {
            // Create payment details record
            PaymentDetails payment = new PaymentDetails
            {
                Id = paymentId,
                TransactionId = paymentId,
                UserId = userId,
                CartId = cart.Id,
                Total = cart.Total,
                Tax = cart.Tax,
                GrandTotal = cart.GrandTotal,
                Currency = "INR",
                Status = "Completed",
                Email = userEmail
            };

            // Create order
            Order order = new Order
            {
                PaymentId = paymentId,
                UserId = userId,
                CreatedDate = DateTime.Now,
                Id = orderId,
                Street = address.Street,
                Locality = address.Locality,
                City = address.City,
                ZipCode = address.ZipCode,
                PhoneNumber = address.PhoneNumber
            };

            foreach (var item in cart.Items)
            {
                OrderItem orderItem = new OrderItem(item.ItemId, item.UnitPrice, item.Quantity, item.Total);
                order.OrderItems.Add(orderItem);
            }

            _orderRepo.Add(order);
            _orderRepo.AddPayment(payment);
            return _orderRepo.SaveChanges();
        }
    }
}
