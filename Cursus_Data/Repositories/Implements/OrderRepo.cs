using Cursus.Models;
using Cursus_Api.Context;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Implements
{
    public class OrderRepo : IOrderRepo
    {
        private readonly ApplicationDbContext _context;

        public OrderRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Order>> GetOrders(string accountId)
        {
            return await _context.Orders.Where(a => a.AccountId == accountId && a.Status == true).ToListAsync();
        }
        public async Task<Order?> GetOrder (string orderId)
        {
            return await _context.Orders.FirstOrDefaultAsync(o=>o.OrderId==orderId);
        }
        public async Task AddOrder(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateOrder(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();  
        }

        public async Task<List<Order>> GetOrders()
        {
          return await _context.Orders.Where(o=>o.Status==true).ToListAsync();
        }

        public async Task<List<Order>> GetOrdersForAdmin()
        {
            return await _context.Orders.ToListAsync();
        }
        public async Task<List<Order>> GetSuccessfulOrdersByAccountId(string accountId)
        {
            try
            {
                var successfulOrders = await _context.Orders
                    .Where(o => o.AccountId == accountId && o.Status == true) // Lọc các đơn hàng có trạng thái thanh toán thành công
                    .ToListAsync();

                return successfulOrders;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving successful orders by account ID", ex);
            }
        }

    }
}
