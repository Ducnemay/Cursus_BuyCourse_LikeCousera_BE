using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Configuration;
using Cursus_Api.Context;
using Cursus_Data.Repositories.Implements;

namespace Cursus.Repositories
{
    public class AccountRepo : BaseRepository<Account>, IAccountRepo
    {
        private readonly IConfiguration _configuration;

        private readonly ApplicationDbContext _context;

        public AccountRepo(ApplicationDbContext context, IConfiguration configuration) : base(context)
        {
            _context = context;
            _configuration = configuration;

        }

        public async Task AddAccountAsync(Account account)
        {
            _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }

        public async Task<Account?> checkuser(string email)
        {
            return await this._context.Accounts.Where(x => x.Email.Equals(email))
                                                  .Include(y => y.Role)
                                                  .FirstOrDefaultAsync();
        }

        
        public Account? FindById(string userId)
        {
            return _context.Accounts.Find(userId);
        }

        public async Task<Account?> FindByIdUserAsync(string id)
        {
            return await _context.Accounts.FindAsync(id);
        }


        public async Task<Account> UpdateAccountAsync(Account account)
        {
             _context.Accounts.Update(account);
             await _context.SaveChangesAsync();
            return account;
        }
        public async Task<Account> GetAccount(string id)
        {
            return await _context.Accounts.FindAsync(id);
        }

        public async Task<List<Account>> GetAllAccount()
        {
            return await _context.Accounts.ToListAsync();
        }
    }
}

