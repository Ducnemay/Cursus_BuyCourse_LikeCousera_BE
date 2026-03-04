using Cursus.Models;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Implements
{
    public class OrderProcessingService : IOrderProcessingService
    {
        private readonly ICartRepo _cartRepo;
        private readonly IOrderDetailRepo _orderDetailRepo;
        private readonly IOrderService _orderService;

        public OrderProcessingService(ICartRepo cartRepo, IOrderDetailRepo orderDetailRepo, IOrderService orderService )
        {
            _cartRepo = cartRepo;
            _orderDetailRepo = orderDetailRepo;
            _orderService = orderService;
        }
        public async Task<Order> CreateNewOrder(string accountId)
        {
            var list = await _cartRepo.getCart(accountId);
            var order = await _orderService.AddOrder(accountId);
            if (list != null && order !=null)
            {
                foreach (var item in list)
                {
                    var itemDetail = new OrderDetail
                    {
                        CourseId = item.course.Id,
                        Total = item.course.Pricing,
                        OrderDetailId = Guid.NewGuid().ToString(),
                        OrderId = order.OrderId,
                        isPayout = false
                    };
                    await _orderDetailRepo.AddOrderDetail(itemDetail);       
                }
                order.Total = list.Sum(t => t.course.Pricing);
                await _orderService.UpdateOrder(order);
                return order;
            }
            return null;
        }
    }
}
