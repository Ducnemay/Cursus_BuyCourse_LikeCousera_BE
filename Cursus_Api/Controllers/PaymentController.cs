using Cursus.Models;
using Cursus_Bussiness.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }
        [HttpGet("Get-All-Payment")]
        public async Task<IActionResult> GetAllPayment()
        {
            try
            {
                var list = await _paymentService.GetAllPayment();
                if (list == null)
                {
                    return NotFound("No payment history");
                }
                return Ok(list);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
        [HttpGet("Get-payment")]
        public async Task<IActionResult> GetPayment(string orderId)
        {
            try
            {
                var payment = await _paymentService.GetPayment(orderId);
                if (payment == null) { return NotFound("Payment couldn't be found"); }
                return Ok(payment);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("Update-payment")]
        public async Task<IActionResult> UpdatePayment(Payment payment)
        {
            try
            {
                if (await _paymentService.UpdatePayment(payment)) return Ok("Payment has been updated");
                return BadRequest("Payment couldn't be updated");
            }
            catch (Exception ex){ return BadRequest(ex.Message); }
        }
    }
}
