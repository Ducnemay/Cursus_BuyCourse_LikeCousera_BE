using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Implements
{
    public class OrderService : IOrderService
    { 
        private readonly IOrderRepo _repo;
        private readonly IAccountRepo _accountRepo;

        public OrderService(IOrderRepo repo, IAccountRepo accountRepo)
        {
            _repo = repo;
            _accountRepo = accountRepo;
        }
        public async Task<List<Order>> getOrders(string accountId)
        {
            return await _repo.GetOrders(accountId);
        }
        public async Task<Order> GetOrder(string orderId)
        {
            return await _repo.GetOrder(orderId);
        }
        public async Task<Order> AddOrder(string accountId)
        {
            var check = await _accountRepo.GetAccount(accountId);
            if (check != null)
            {
                var order = new Order
                {
                    AccountId = accountId,
                    OrderId = Guid.NewGuid().ToString(),
                    Status = false,
                };
                await _repo.AddOrder(order);
                return order;
            }
            return null;
        }
        public async Task UpdateOrder(Order order)
        {
            await _repo.UpdateOrder(order); 
        }

        public async Task<List<Order>> getOrders()
        {
            return await _repo.GetOrders();

        }
    }
}
