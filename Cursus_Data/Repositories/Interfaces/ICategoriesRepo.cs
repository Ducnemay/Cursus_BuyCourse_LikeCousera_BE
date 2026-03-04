using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cursus.Models;

namespace Cursus.Repositories.Interfaces
{
    public interface ICategoriesRepo
    {
       Task AddCategoriesAsync(Category category);
       Task<Category> GetCategory(string id);
        Task<List<Category>> GetAllCategory();
        Task UpdateCategory(Category category);
        Task CreateCategory(Category category);
    }
}
