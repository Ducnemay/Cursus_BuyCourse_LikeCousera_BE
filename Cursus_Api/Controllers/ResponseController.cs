using Cursus.Repositories.Services;
using Microsoft.AspNetCore.Mvc;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus.Repositories.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cursus_Bussiness.Service.Interfaces;
using Cursus.DTOs.AccountDTO;
using Cursus_Data.Models.DTOs.LessonDTO;
using Cursus_Data.Models.Entities;
using Cursus_Bussiness.Service.Implements;
namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResponseController : ControllerBase
    {
        private readonly IResponseService _responseService;

        public ResponseController(IResponseService responseService)
        {
            _responseService = responseService;
        }

        [HttpGet("Get-By-{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var response = await _responseService.GetById(id);

                if (response == null)
                {
                    return NotFound(new { message = $"Response with Id: {id} not found." });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving response with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var response = await _responseService.GetAll();

                if (response == null || response.Count == 0)
                {
                    return NotFound(new { message = "No response found." });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving response: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("Delete-{id}")]
        public async Task<IActionResult> DeleteResponse(string id)
        {
            try
            {
                var response = await _responseService.GetById(id);
                if (response == null)
                {
                    return NotFound(new { message = $"Response with Id {id} not found." });
                }

                if (response.IsActive == false)
                {
                    return BadRequest(new { message = $"Response with Id {id} has already been deleted." });
                }

                await _responseService.Delete(id);
                return Ok(new { message = $"Response with Id {id} has been deleted." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting response with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Enable-{id}")]
        public async Task<IActionResult> EnableResponse(string id)
        {
            try
            {
                var response = await _responseService.GetById(id);
                if (response == null)
                {
                    return NotFound(new { message = $"Response with Id {id} not found." });
                }

                if (response.IsActive == true)
                {
                    return BadRequest(new { message = $"Response with Id {id} is already enabled." });
                }

                await _responseService.Enable(id);
                return Ok(new { message = $"Response with Id {id} has been enabled." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enabling response with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Create-Response")]
        public async Task<IActionResult> CreateResponse([FromQuery] string studentId, [FromQuery] string questionId, [FromQuery] string answerId, [FromQuery] string quizId)
        {
            try
            {
             

                var createdMarkDTO = await _responseService.Create( studentId, questionId, answerId,quizId);
                return Ok(createdMarkDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



    }
}