using Cursus.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface IPaymentRepo
    {
        Task UpdatePayment(Payment payment);
        Task CreatePayment(Payment payment);
        Task<Payment> GetPayment(string paymentId);
        Task<List<Payment>> GetAllPayment();
        Task<bool> HasSuccessfulPayment(string accountId, string courseId);
    }
}
