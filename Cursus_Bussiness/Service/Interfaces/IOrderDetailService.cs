using Cursus_Data.Models.DTOs.OrderDetailDTO;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
    public interface IOrderDetailService
    {
        Task<List<GetOrderDetailDTO>> GetOrderDetails(string orderId);
        Task<OrderDetail> GetOrderDetail(string orderDetailId);
        Task<bool> UpdatePayoutStatus(string orderDetailId);
    }
}
