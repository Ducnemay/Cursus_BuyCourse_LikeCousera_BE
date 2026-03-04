using Cursus.Models;
using Cursus_Api.Context;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Implements
{
    public class CourseOfAccountRepo : ICourseOfAccountRepo
    {
        private readonly ApplicationDbContext _context;

        public CourseOfAccountRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> check(string accountId, string courseId)
        {
            var check = await _context.CourseOfAccounts.FirstOrDefaultAsync(a => a.AccountId == accountId && a.CourseId == courseId);
            if (check!=null)
            {
                return true;
            }
            return false;
        }
        public async Task<CourseOfAccount> GetById(string id)
        {
            return await _context.CourseOfAccounts.FindAsync(id);
        }
       
    }
}
