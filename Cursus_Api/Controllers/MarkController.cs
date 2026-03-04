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
namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarkController : ControllerBase
    {
        private readonly IMarkService _markService;

        public MarkController(IMarkService markService)
        {
            _markService = markService;
        }

        [HttpGet("Get-By-{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var mark = await _markService.GetById(id);

                if (mark == null)
                {
                    return NotFound(new { message = $"Mark with Id: {id} not found." });
                }

                return Ok(mark);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving mark with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var mark = await _markService.GetAll();

                if (mark == null || mark.Count == 0)
                {
                    return NotFound(new { message = "No mark found." });
                }

                return Ok(mark);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving mark: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("Delete-{id}")]
        public async Task<IActionResult> DeleteMark(string id)
        {
            try
            {
                var mark = await _markService.GetById(id);
                if (mark == null)
                {
                    return NotFound(new { message = $"Mark with Id {id} not found." });
                }

                if (mark.IsActive == false)
                {
                    return BadRequest(new { message = $"Mark with Id {id} has already been deleted." });
                }

                await _markService.Delete(id);
                return Ok(new { message = $"Mark with Id {id} has been deleted." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting mark with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Enable-{id}")]
        public async Task<IActionResult> EnableMark(string id)
        {
            try
            {
                var mark = await _markService.GetById(id);
                if (mark == null)
                {
                    return NotFound(new { message = $"Mark with Id {id} not found." });
                }

                if (mark.IsActive == true)
                {
                    return BadRequest(new { message = $"Mark with Id {id} is already enabled." });
                }

                await _markService.Enable(id);
                return Ok(new { message = $"Mark with Id {id} has been enabled." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enabling mark with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPut("Update-{id}")]
        public async Task<IActionResult> UpdateMark(string id, [FromBody] MarkDTO markDTO)
        {
            try
            {
                if (markDTO == null)
                {
                    return BadRequest(new { message = "Mark update data is null." });
                }

                var mark = await _markService.GetById(id);
                if (mark == null)
                {
                    return NotFound(new { message = $"Mark with Id {id} not found." });
                }

                if (markDTO.Score == null)
                {
                    return BadRequest(new { message = "Score data is null." });
                }

                // Debug information to check values
                Console.WriteLine($"Updating mark with Id {id}. Old Score: {mark.Score}, New Score: {markDTO.Score}");

                mark.Score = markDTO.Score;
                var updatedMark = await _markService.Update(mark);
                return Ok(updatedMark);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating mark with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost("Create-Mark")]
        public async Task<IActionResult> CreateMark([FromBody] MarkDTO markDTO, [FromQuery] string studentId, [FromQuery] string quizId)
        {
            try
            {
                if (markDTO == null)
                {
                    return BadRequest(new { message = "Mark data is null." });
                }

                var createdMarkDTO = await _markService.Create(markDTO, studentId, quizId);
                return Ok(createdMarkDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("calculate")]
        public async Task<IActionResult> CalculateMark([FromQuery] string quizId, [FromQuery] string studentId)
        {
            if (string.IsNullOrEmpty(quizId) || string.IsNullOrEmpty(studentId))
            {
                return BadRequest("QuizId and StudentId are required.");
            }

            try
            {
                var mark = await _markService.CalculateMark(quizId, studentId);
                return Ok(mark);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it
                Console.WriteLine($"An error occurred: {ex.Message}");
                return StatusCode(500, "An error occurred while calculating the mark.");
            }
        }
        [HttpGet("Check-Mark")]
        public async Task<IActionResult> CheckMark([FromQuery] string accountId, [FromQuery] string quizId)
        {
            try
            {
                var mark = await _markService.CheckMark(accountId,quizId);
                return Ok(mark);
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"An error occurred: {ex.Message}");
                return StatusCode(500, "An error occurred while checking the mark.");
            }
        }


    }

}
