using Cursus.Models;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Implements
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepo _paymentRepo;

        public PaymentService(IPaymentRepo paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }
        public async Task<bool> UpdatePayment(Payment payment)
        {
            try { await _paymentRepo.UpdatePayment(payment);
                return true; }
            catch (Exception ex) { return false; }            
        }
        public async Task<Payment> CreatePayment(string orderId, string transactionCode)
        {
        try {
                var payment = new Payment
                { 
                    OrderId = orderId,
                    PaymentId = Guid.NewGuid().ToString(),
                    TransactionCode = transactionCode
                };
                await _paymentRepo.CreatePayment(payment); 
                return payment; 
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }
        public async Task<Payment> GetPayment(string orderId)
        {
            return await _paymentRepo.GetPayment(orderId);
        }
        public async Task<List<Payment>> GetAllPayment()
        {
            return await _paymentRepo.GetAllPayment();
        }
    }
}
