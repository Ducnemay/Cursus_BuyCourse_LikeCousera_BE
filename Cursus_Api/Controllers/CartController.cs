using Cursus_Bussiness.Service.Interfaces;
using Grpc.Core;
using Microsoft.AspNetCore.Mvc;

namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        [HttpGet("get-account-cart")]
        public async Task<IActionResult> GetCartDetails(string accountId)
        {
            try {
                var list = await _cartService.GetCartDetails(accountId);
                if (list == null) return NotFound("Couldn't find");
                return Ok(list);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
        [HttpDelete("Delete-cart")]
        public async Task<IActionResult> DeleteCart(string accountId)
        {
            try
            {
                var deleted = await _cartService.DeleteCart(accountId);
                if (!deleted) return NotFound("Your cart have nothing.");
                return Ok("Cart have been removed");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("Delete-item-in-cart")]
        public async Task<IActionResult> DeleteItemInCart(string cartDetailId)
        {
            try
            {
                var deleted = await _cartService.DeleteItemCart(cartDetailId);
                if (!deleted) return NotFound();
                return Ok("Deleted");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("Get-item-cart")]
        public async Task<IActionResult> GetItemCart(string cartDetailId)
        {
            try
            {
                var item = await _cartService.GetCartDetail(cartDetailId);
                if (item == null) return NotFound();
                return Ok(item);
            }
            catch (Exception ex)
            {
               return BadRequest(ex.Message);
            }
        }
        [HttpPost("Add-item-cart")]
        public async Task<IActionResult> AddItemCart(string accountId, string courseId)
        {
            try
            {
                var result = await _cartService.AddItemCart(accountId, courseId);

                if (result == "Item added to cart successfully.")
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"An unexpected error occurred: {ex.Message}");
            }
        }


    }
}
