using Cursus.Models;
using Cursus_Api.Context;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Implements
{
    public class ChatRepository : BaseRepository<Messages>, IChatRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ChatRepository(ApplicationDbContext context, IConfiguration configuration) : base(context)
        {
            _context = context;
            _configuration = configuration;

        }

        public Task<Messages> GetAccount(string id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Messages>> GetAll()
        {
            return await _context.Messages.ToListAsync();

        }

    }
}
