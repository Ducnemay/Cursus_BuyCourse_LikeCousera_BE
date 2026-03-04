using Cursus_Data.Models.DTOs.CartDTO;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
    public interface ICartService
    {
        Task<List<CartDetailDTO>> GetCartDetails(string accountId);
        Task<bool> DeleteCart(string accountId);
        Task<string> AddItemCart(string accountId, string courseId);
        Task<bool> DeleteItemCart(string CartDetailId);
        Task<CartDetail> GetCartDetail(string cartDetailId);
    }
}
