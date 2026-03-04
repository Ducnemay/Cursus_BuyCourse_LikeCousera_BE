using Cursus.Models;
using Cursus_Bussiness.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("get-specific-order")]
        public async Task<IActionResult> GetOrder(string orderId)
        {
            try
            {
                var order = await _orderService.GetOrder(orderId);
                if (order == null) return NotFound("Couldn't find");
                return Ok(order);
            }
            catch (Exception ex) { return BadRequest(ex.Message); } 
        }

        [HttpGet("Get-Orders")]
        public async Task<IActionResult> GetOrders(string accountId)
        {
            try
            {
                var list = await _orderService.getOrders(accountId);
                if (list == null) return NotFound("Couldn't find");
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("Get-OrderList")]
        public async Task<IActionResult> GetOrderList()
        {
            try
            {
                var list = await _orderService.getOrders();
                if (list == null) return NotFound("Couldn't find");
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Add-Order")]
        public async Task<IActionResult> AddOrder(string accountId)
        {
            try
            {
                var added = await _orderService.AddOrder(accountId);
                //if (added == null) return BadRequest("Couldn't added");
                return Ok("Order had been added");
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
