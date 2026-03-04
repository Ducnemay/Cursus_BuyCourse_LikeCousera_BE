using Cursus.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface IOrderRepo
    {
        Task<List<Order>> GetOrders(string accountId);
        Task<List<Order>> GetOrders();
        Task<Order?> GetOrder(string orderId);
        Task AddOrder(Order order);
        Task UpdateOrder(Order order);
        Task<List<Order>> GetOrdersForAdmin();
        Task<List<Order>> GetSuccessfulOrdersByAccountId(string accountId);
    }
}
