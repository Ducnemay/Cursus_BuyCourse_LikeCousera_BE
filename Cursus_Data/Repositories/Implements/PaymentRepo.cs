using Cursus.Models;
using Cursus_Api.Context;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Implements
{
    public class PaymentRepo : IPaymentRepo
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task UpdatePayment(Payment payment)
        {
            _context.Update(payment);
             await _context.SaveChangesAsync();
        }
        public async Task CreatePayment(Payment payment)
        {
            _context.Add(payment);
            await _context.SaveChangesAsync();
        }
        public async Task<Payment> GetPayment(string orderId) 
        {
            return await _context.Payments.FirstOrDefaultAsync(p=>p.OrderId==orderId);
        }
        public async Task<List<Payment>> GetAllPayment()
        {
            return await _context.Payments.Where(x=>x.Status == true).ToListAsync();
        }
        public async Task<bool> HasSuccessfulPayment(string accountId, string courseId)
        {
            return await _context.Payments
                .Include(p => p.Order)
                .AnyAsync(p => p.Order.AccountId == accountId &&
                               p.Order.OrderDetails.Any(od => od.CourseId == courseId) &&
                               p.Status == true);
        }
    }
}
