using Cursus.DTOs.RoleDTO;
using Cursus.Models;
using Cursus.DTOs.AccountDTO;
using Cursus_Data.Repositories.Interfaces;

namespace Cursus.Repositories.Interfaces
{
    public interface IAccountRepo : IBaseRepository<Account>
    {
        Task<Account> checkuser(string email);
        Task AddAccountAsync(Account account);
        Task<Account> UpdateAccountAsync(Account account);
        Task<Account?> FindByIdUserAsync(string id);
        Task<Account> GetAccount(string id);
        Task<List<Account>> GetAllAccount();
    }
}