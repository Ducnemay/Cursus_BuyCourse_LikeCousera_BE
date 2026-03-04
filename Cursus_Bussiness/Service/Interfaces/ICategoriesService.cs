using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cursus.Models;

namespace Cursus.Repositories.Services
{
    public interface ICategoriesService
    {
        Task<Category> GetById(string id);
        Task<List<Category>> GetAll();
        Task<Category> Delete(string id);
        Task<Category> Enable(string id);
        Task<Category> Update(Category updatedCategory);
        Task<Category> Create(Category newCategory);
    }
}
