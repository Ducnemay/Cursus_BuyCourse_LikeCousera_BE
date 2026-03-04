using Cursus_Bussiness.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly IOrderDetailService _orderDetailService;

        public OrderDetailController(IOrderProcessingService orderProcessingService, IOrderDetailService orderDetailService)
        {
            _orderProcessingService = orderProcessingService;
            _orderDetailService = orderDetailService;
        }
        [HttpGet("Get-orders")]
        public async Task<IActionResult> GetOrderDetails(string orderId)
        {
            try
            {
                var list = await _orderDetailService.GetOrderDetails(orderId);
                if (list == null) return NotFound("Couldn't find");
                return Ok(list);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
        [HttpGet("Get-specific-order")]
        public async Task<IActionResult> GetOrderDetail(string orderDetailId)
        {
            try
            {
                var item = await _orderDetailService.GetOrderDetail(orderDetailId);
                if (item == null) return NotFound("Couldn't find");
                return Ok(item);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
        [HttpPost("Create-new-order")]
        public async Task<IActionResult> CreateNewOrder(string accountId)
        {
            try
            {
                var check = await _orderProcessingService.CreateNewOrder(accountId);
                if (check == null) return BadRequest("There are problems. How did you bypass our payment?");
                return Ok("Order have been created");
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("UpdateStatusPayout")]
        public async Task<IActionResult> UpdateStatusPayout(string orderDetailId)
        {
            try
            {
                var check = await _orderDetailService.UpdatePayoutStatus(orderDetailId);
                if (!check) return BadRequest("Payout to the instructor had been sent before");
                return Ok("Payout to the instructor has been sent");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
