using Cursus_Data.Models.DTOs.OrderDetailDTO;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface IOrderDetailRepo
    {
        Task<List<GetOrderDetailDTO>> GetOrderDetails(string orderId);
        Task<OrderDetail?> GetOrderDetail(string orderDetailId);
        Task AddOrderDetail(OrderDetail orderDetail);
        Task UpdateOrderDetail(OrderDetail orderDetail);
    }
}
