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
    public class ResponseRepo : IResponseRepo
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        public ResponseRepo(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

        }

        public async Task<Response> GetResponse(string id)
        {
            return await _context.Responses.FindAsync(id);
        }
        public async Task<List<Response>> GetAllResponse()
        {
            return await _context.Responses.ToListAsync();

        }
        public async Task UpdateResponse(Response response)
        {
            _context.Responses.Update(response);
            await _context.SaveChangesAsync();
        }
        public async Task CreateResponse(Response newresponse)
        {
            if (newresponse == null)
            {
                throw new ArgumentNullException(nameof(newresponse));
            }

            await _context.Responses.AddAsync(newresponse);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Response>> GetAllResponseByStudentIdAndQuizId(string studentId, string quizId)
        {
            return await _context.Responses
                                 .Where(x => x.StudentId == studentId && x.Quiz.Id == quizId)
                                 .ToListAsync();
        }



    }
}
