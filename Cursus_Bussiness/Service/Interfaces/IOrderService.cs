using Cursus.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
    public interface IOrderService
    {
        Task<Order> AddOrder(string accountId);
        Task<Order> GetOrder(string orderId);
        Task<List<Order>> getOrders(string accountId);
        Task UpdateOrder(Order order);
        Task<List<Order>> getOrders();

    }
}
