using Cursus.Models;
using Cursus_Api.Context;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cursus.Models;
using Microsoft.EntityFrameworkCore;

namespace Cursus_Data.Repositories.Implements
{
    public class MarkRepo : IMarkRepo
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        public MarkRepo(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

        }
       
        public async Task<Mark> GetMark(string id)
        {
            return await _context.Marks.FindAsync(id);
        }
        public async Task<List<Mark>> GetAllMark()
        {
            return await _context.Marks.ToListAsync();

        }
        public async Task UpdateMark(Mark mark)
        {
            _context.Marks.Update(mark);
            await _context.SaveChangesAsync();
        }
        public async Task CreateMark(Mark newmark)
        {
            if (newmark == null)
            {
                throw new ArgumentNullException(nameof(newmark));
            }

            await _context.Marks.AddAsync(newmark);
            await _context.SaveChangesAsync();
        }

        public async Task<Mark> CheckMark(string accountId, string quizId)
        {
            return await _context.Marks
                .Where(mark => mark.StudentId == accountId && mark.QuizId == quizId)
                .FirstOrDefaultAsync();
        }

    }
}
