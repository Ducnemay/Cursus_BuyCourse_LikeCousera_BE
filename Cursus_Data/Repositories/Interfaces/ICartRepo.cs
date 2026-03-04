using Cursus_Data.Models.DTOs.CartDTO;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface ICartRepo
    {
        Task AddItemCart(CartDetail cartDetail);
        Task DeleteItemCart(CartDetail cartDetail);
        Task DeleteCart(string accountId);
        Task<List<CartDetailDTO>> getCart(string accountId);
        Task<CartDetail> getItemCart(string cartDetailId);
        Task<CartDetail> getItemCartExist(string accountId);
        Task<CartDetail> GetCartDetail(string accountId, string courseId);
    }
}
