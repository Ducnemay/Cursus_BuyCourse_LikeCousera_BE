using Cursus.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
    public interface IOrderProcessingService
    {
        Task<Order> CreateNewOrder(string accountId);
    }
}
