using Cursus.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> UpdatePayment(Payment payment);
        Task<Payment> CreatePayment(string orderId, string transactionCode);
        Task<Payment> GetPayment(string orderId);
        Task<List<Payment>> GetAllPayment();

    }
}
