using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus.Repositories.Services;
using Cursus_Api.Context;
using Cursus_Data.Models.DTOs.AccountDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Security.Claims;

namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : Controller
    {

        private readonly IAccountService account;

        public AccountController(IAccountService account)
        {
            this.account = account;

        }

        [AllowAnonymous]
        [Route("registration")]
        [HttpPost]
        public async Task<IActionResult> Registration(RegisterDTO account)
        {
            try
            {
                var a = await this.account.Registration(account);
                return Ok(a);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO forgotPasswordRequest)
        {
            var result = await account.ForgotPasswordAsync(forgotPasswordRequest);
            if (!result)
            {
                return BadRequest("Failed to send reset password email.");
            }

            return Ok("Reset password email sent.");
        }
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO resetPasswordRequest)
        {
            try
            {
                Console.WriteLine($"Resetting password for email: {resetPasswordRequest.Email}");
                var result = await account.ResetPasswordAsync(resetPasswordRequest.Email, resetPasswordRequest.Token, resetPasswordRequest.NewPassword);
                if (!result)
                {

                    return BadRequest();
                }

                return Ok("Password reset successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Internal server error: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet("list-inbox")]
        public async Task<IActionResult> ListInbox(string accountId, string withUser)
        {
            try
            {
                var inboxMessages = await account.ListInbox(accountId, withUser);
                if (inboxMessages == null)
                {
                    return NotFound("No messages found.");
                }

                return Ok(inboxMessages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("list-last-chat")]
        public async Task<IActionResult> ListChat(string accountId)
        {
            try
            {
                var listChat = await account.ListChat(accountId);
                if (listChat == null)
                {
                    return NotFound("No chat found.");
                }

                return Ok(listChat);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("list-all-account-chat")]
        public async Task<IActionResult> ListAllAccountChat(string accountId)
        {
            try
            {
                var listChat = await account.ListAllChat(accountId);
                if (listChat == null)
                {
                    return NotFound("No chat found.");
                }

                return Ok(listChat);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



        [HttpPost("try-inbox")]
        public async Task<IActionResult> TryInbox([FromBody] ChatInBoxDTO chatInBoxDTO, string accountId)
        {
            try
            {
                var result = await account.TryInbox(chatInBoxDTO, accountId);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }

                return Ok(result.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



        [HttpPost("Enable-{accountId}")]
        public async Task<IActionResult> EnableAccount(string accountId)
        {
            try
            {
                var account = await this.account.GetById(accountId);
                if (account == null)
                {
                    return NotFound(new { message = $"Account with Id {accountId} not found." });
                }

                if (account.IsActive == true)
                {
                    return BadRequest(new { message = $"Account with Id {accountId} is already enabled." });
                }

                await this.account.EnableAccount(accountId);
                return Ok(new { message = $"Account with Id {accountId} has been enabled." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enabling Account with Id {accountId}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("Delete-{accountId}")]
        public async Task<IActionResult> DeleteAccount(string accountId)
        {
            try
            {
                var account = await this.account.GetById(accountId);
                if (account == null)
                {
                    return NotFound(new { message = $"Account with Id {accountId} not found." });
                }

                if (account.IsActive == false)
                {
                    return BadRequest(new { message = $"Account with Id {accountId} is already delete." });
                }

                await this.account.DeleteAccount(accountId);
                return Ok(new { message = $"Account with Id {accountId} has been deleted." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error delete Account with Id {accountId}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }

        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var account = await this.account.GetAll();

                if (account == null)
                {
                    return NotFound(new { message = "No account found." });
                }

                return Ok(account);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving account: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetById(string accountId)
        {
            try
            {
                var account = await this.account.GetById(accountId);

                if (account == null)
                {
                    return NotFound(new { message = $"Account with Id: {accountId} not found." });
                }

                return Ok(account);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving account with Id {accountId}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [Route("log-in")]
        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO account)
        {
            try
            {
                var a = await this.account.Login(account);
                return Ok(a);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("update")]
        [HttpPost]
        public async Task<IActionResult> EditAccount(EditAccountDTO edit)
        {
            try
            {
                var a = await this.account.EditAccount(edit);
                return Ok(a);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Route("update-image")]
        [HttpPost]
        public async Task<IActionResult> EditImageAccount(EditAccountImageDTO edit)
        {
            try
            {
                var a = await this.account.EditImageAccount(edit);
                return Ok(a);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
    }
    }
