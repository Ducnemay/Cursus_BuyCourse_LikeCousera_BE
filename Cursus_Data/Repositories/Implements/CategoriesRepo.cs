    using Cursus.Models;
    using Cursus.Repositories.Interfaces;
    using Cursus_Api.Context;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Implements
{
    public class CategoriesRepo : ICategoriesRepo
    {

        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        public CategoriesRepo(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

        }
        public async Task AddCategoriesAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }
        public async Task<Category> GetCategory(string id)
        {
            return await _context.Categories.FindAsync(id);
        }
        public async Task<List<Category>> GetAllCategory()
        {
            return await _context.Categories.ToListAsync();

        }
        public async Task UpdateCategory(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }
        public async Task CreateCategory(Category newCategory)
        {
            if (newCategory == null)
            {
                throw new ArgumentNullException(nameof(newCategory));
            }

            await _context.Categories.AddAsync(newCategory);
            await _context.SaveChangesAsync();
        }
    }
}





