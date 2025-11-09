using ePizzaHub.Entities;
using ePizzaHub.Repositories.Interfaces;
using ePizzaHub.Repositories.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using X.PagedList;

namespace ePizzaHub.Repositories.Implementations
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        private AppDbContext appContext
        {
            get
            {
                return _dbContext as AppDbContext;
            }
        }
        public OrderRepository(DbContext dbContext) : base(dbContext)
        {

        }

        public IEnumerable<Order> GetUserOrders(int UserId)
        {
            return appContext.Orders
               .Include(o => o.OrderItems)
               .Where(x => x.UserId == UserId).ToList();
        }

        public OrderModel GetOrderDetails(string orderId)
        {
            // SQLite doesn't support APPLY operations, so we need to load data separately
            var order = appContext.Orders
                .Where(o => o.Id == orderId)
                .FirstOrDefault();

            if (order == null)
                return null;

            // Load order items separately to avoid APPLY operation
            var items = (from orderItem in appContext.OrderItems
                                      join item in appContext.Items
                                      on orderItem.ItemId equals item.Id
                                      where orderItem.OrderId == orderId
                                      select new ItemModel
                                      {
                                          Id = orderItem.Id,
                                          Name = item.Name,
                                          Description = item.Description,
                                          ImageUrl = item.ImageUrl,
                                          Quantity = orderItem.Quantity,
                                          ItemId = item.Id,
                                          UnitPrice = orderItem.UnitPrice
                        }).ToList();

            // Get payment details for grand total
            var payment = appContext.PaymentDetails.Where(p => p.Id == order.PaymentId).FirstOrDefault();
            
            var model = new OrderModel
            {
                Id = order.Id,
                UserId = order.UserId,
                CreatedDate = order.CreatedDate,
                Items = items,
                PaymentId = order.PaymentId,
                Locality = order.Locality,
                Street = order.Street,
                ZipCode = order.ZipCode,
                City = order.City,
                PhoneNumber = order.PhoneNumber
            };
            
            // Calculate totals
            if (items.Count > 0)
            {
                decimal subTotal = 0;
                foreach (var item in items)
                {
                    item.Total = item.UnitPrice * item.Quantity;
                    subTotal += item.Total;
                }
                model.Total = subTotal;
                model.Tax = Math.Round((model.Total * 5) / 100, 2);
                model.GrandTotal = payment != null ? payment.GrandTotal : (model.Tax + model.Total);
            }
            else if (payment != null)
            {
                model.Total = payment.Total;
                model.Tax = payment.Tax;
                model.GrandTotal = payment.GrandTotal;
            }

            return model;
        }

        public PagingListModel<OrderModel> GetOrderList(int page, int pageSize)
        {
            var pagingModel = new PagingListModel<OrderModel>();
            var data = (from order in appContext.Orders
                        join payment in appContext.PaymentDetails
                        on order.PaymentId equals payment.Id
                        select new OrderModel
                        {
                            Id = order.Id,
                            UserId = order.UserId,
                            PaymentId = payment.Id,
                            CreatedDate = order.CreatedDate,
                            GrandTotal = payment.GrandTotal,
                            Locality = order.Locality
                        });

            int itemCounts = data.Count();
            var orders = data.Skip((page - 1) * pageSize).Take(pageSize);

            var pagedListData = new StaticPagedList<OrderModel>(orders, page, pageSize, itemCounts);

            pagingModel.Data = pagedListData;
            pagingModel.Page = page;
            pagingModel.PageSize = pageSize;
            pagingModel.TotalRows = itemCounts;
            return pagingModel;
        }

        public void AddPayment(PaymentDetails payment)
        {
            appContext.PaymentDetails.Add(payment);
        }
    }
}
