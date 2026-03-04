using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.OrderDetailDTO;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Implements
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IOrderDetailRepo _repo;
        private readonly ICartRepo _cartRepo;

        public OrderDetailService(IOrderDetailRepo repo, ICartRepo cartRepo)
        {
            _repo = repo;
            _cartRepo = cartRepo;
        }
        public async Task<List<GetOrderDetailDTO>> GetOrderDetails(string orderId)
        {
            return await _repo.GetOrderDetails(orderId);
        }
        public async Task<OrderDetail> GetOrderDetail(string orderDetailId)
        {
            return await _repo.GetOrderDetail(orderDetailId);
        }
       public async Task<bool> UpdatePayoutStatus(string orderDetailId)
        {
            var detail = await _repo.GetOrderDetail(orderDetailId);
            if(detail != null && detail.isPayout == false) { 
                detail.isPayout = true;
                await _repo.UpdateOrderDetail(detail);
                return true;
            }
            return false;
        }
    }
}
