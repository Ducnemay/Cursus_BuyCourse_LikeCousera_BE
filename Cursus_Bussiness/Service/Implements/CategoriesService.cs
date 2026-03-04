using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus_Api.Context;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cursus.Repositories.Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly IConfiguration _configuration;
        private readonly ICategoriesRepo _categoriesRepo;
        private readonly ApplicationDbContext _context;

        public CategoriesService(ApplicationDbContext context, IConfiguration configuration, ICategoriesRepo categoriesRepo)
        {
            _context = context;
            _configuration = configuration;
            _categoriesRepo = categoriesRepo;
        }

        public async Task<Category> GetById(string id)
        {
            try
            {
                var category = await _categoriesRepo.GetCategory(id);
                return category;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving category with Id {id}: {ex.Message}", ex);
            }
        }

        public async Task<List<Category>> GetAll()
        {
            try
            {
                var categories = await _categoriesRepo.GetAllCategory();
                return categories;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving categories: {ex.Message}", ex);
            }
        }

        public async Task<Category> Delete(string id)
        {
            try
            {
                var categories = await _categoriesRepo.GetCategory(id);
                categories.IsActive = false;
                categories.DeleteAt = DateTime.UtcNow;
                await _categoriesRepo.UpdateCategory(categories);
                return categories;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting category with Id {id}: {ex.Message}", ex);
            }
        }

        public async Task<Category> Enable(string id)
        {
            try
            {
                var categories = await _categoriesRepo.GetCategory(id);
               
                categories.IsActive = true;
                await _categoriesRepo.UpdateCategory(categories);

                return categories;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error enabling category with Id {id}: {ex.Message}", ex);
            }
        }
        public async Task<Category> Update(Category updatedCategory)
        {
            try
            {
                var category = await _categoriesRepo.GetCategory(updatedCategory.Id);
                if (category == null)
                {
                    throw new ArgumentException($"Category with Id {updatedCategory.Id} not found.");
                }

                category.CategoryDescription = updatedCategory.CategoryDescription; // Update other properties as needed
                category.UpdateAt = DateTime.UtcNow;
                await _categoriesRepo.UpdateCategory(category);

                return category;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating category with Id {updatedCategory.Id}: {ex.Message}", ex);
            }
        }
        public async Task<Category> Create(Category newCategory)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(newCategory.CategoryDescription))
                {
                    throw new ArgumentException("CategoryDescription cannot be empty.");
                }
                newCategory.IsActive = true;
                newCategory.CreateAt = DateTime.UtcNow;
                newCategory.Id = GenerateCategoryId().ToString();
                await _categoriesRepo.CreateCategory(newCategory);

                return newCategory;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating category: {ex.Message}", ex);
            }
        }
        private int GenerateCategoryId()
        {
            var random = new Random();
            return random.Next(1, 1000);
        }
    }
}
  
