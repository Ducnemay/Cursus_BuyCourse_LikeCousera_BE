using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus.Repositories.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cursus_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService _categoriesService;

        public CategoriesController(ICategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        [HttpGet("Get-By-{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var category = await _categoriesService.GetById(id);

                if (category == null)
                {
                    return NotFound(new { message = $"Category with Id: {id} not found." });
                }

                return Ok(category);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving category with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var categories = await _categoriesService.GetAll();

                if (categories == null || categories.Count == 0)
                {
                    return NotFound(new { message = "No categories found." });
                }

                return Ok(categories);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving categories: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("Delete-{id}")]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            try
            {
                var category = await _categoriesService.GetById(id);
                if (category == null)
                {
                    return NotFound(new { message = $"Category with Id {id} not found." });
                }

                if (category.IsActive == false)
                {
                    return BadRequest(new { message = $"Category with Id {id} has already been deleted." });
                }

                await _categoriesService.Delete(id);
                return Ok(new { message = $"Category with Id {id} has been deleted." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting category with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Enable-{id}")]
        public async Task<IActionResult> EnableCategory(string id)
        {
            try
            {
                var category = await _categoriesService.GetById(id);
                if (category == null)
                {
                    return NotFound(new { message = $"Category with Id {id} not found." });
                }

                if (category.IsActive == true)
                {
                    return BadRequest(new { message = $"Category with Id {id} is already enabled." });
                }

                await _categoriesService.Enable(id);
                return Ok(new { message = $"Category with Id {id} has been enabled." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enabling category with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPut("Update-{id}")]
        public async Task<IActionResult> UpdateCategory(string id, [FromBody] CategoryDTO categoryDTO)
        {
            try
            {
                if (categoryDTO == null)
                {
                    return BadRequest(new { message = "Category update data is null." });
                }

                var category = await _categoriesService.GetById(id);
                if (category == null)
                {
                    return NotFound(new { message = $"Category with Id {id} not found." });
                }

                category.CategoryDescription = categoryDTO.CategoryDescription;
                // Update other fields if necessary

                var updatedCategory = await _categoriesService.Update(category);
                return Ok(updatedCategory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating category with Id {id}: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDTO categoryDTO)
        {
            try
            {
                if (categoryDTO == null || string.IsNullOrWhiteSpace(categoryDTO.CategoryDescription))
                {
                    return BadRequest(new { message = "Category object or CategoryDescription is null or empty." });
                }

                var newCategory = new Category
                {
                    CategoryDescription = categoryDTO.CategoryDescription,
            
                };

                var createdCategory = await _categoriesService.Create(newCategory);
                return CreatedAtAction(nameof(GetById), new { id = createdCategory.Id }, createdCategory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating category: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}


