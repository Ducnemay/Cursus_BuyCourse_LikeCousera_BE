using Cursus.DTOs.RoleDTO;
using Cursus.Models;
using Cursus.DTOs.AccountDTO;
using Cursus_Data.Models.DTOs.AccountDTO;

namespace Cursus.Repositories.Interfaces
{
    public interface IAccountService
    {

        Task<Account> Registration(RegisterDTO request);
        Task<string> Login(LoginDTO request);
        Task<bool> ForgotPasswordAsync(ForgotPasswordDTO forgotPasswordRequest);
        Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
        Task<List<ChatDTO>> ListInbox(string userEmail, string withUser);
        Task<List<AccountChatDTO>> ListChat(string userEmail);
        Task<bool> TryInbox(ChatInBoxDTO chatInBoxDTO, string userEmail,  string message);
        Task<(bool Success, string Message)> TryInbox(ChatInBoxDTO chatInBoxDTO, string userId);

       

        Task<List<ChatOfAllAccountDTO>> ListAllChat(string accountId);


        Task<Account> DeleteAccount(string accountId);
        Task<Account> GetById(string id);
        Task<Account> EnableAccount(string accountId);
        Task<List<Account>> GetAll();
        Task<Account> EditAccount( EditAccountDTO edit);
        Task<Account> EditImageAccount(EditAccountImageDTO edit);

    }
}