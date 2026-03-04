using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Cursus_Api.Context;
using Cursus_Data.Models.DTOs.AccountDTO;
using AutoMapper;
using Cursus_Data.Repositories.Interfaces;
using System;
using Cursus_Business.Common;
using Cursus_Data.Models.Entities;
using Cursus_Api.Hubs;
using Cursus_Business.Exceptions.ErrorHandler;
using System.Reflection.Metadata.Ecma335;



namespace Cursus.Repositories.Services
{
    public class AccountService : IAccountService
    {
        private readonly IConfiguration _configuration;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IEmailService _emailService;
        private readonly IAccountRepo _accountRepo;
        private readonly IMapper _mapper;
        private readonly IChatRepository _chatRepository;


        public AccountService(IConfiguration configuration, IEmailService emailService, IAccountRepo accountRepo,
            IMapper mapper, IChatRepository chatRepository, IHubContext<ChatHub> hubContext)
        {
            _configuration = configuration;
            _emailService = emailService;
            _accountRepo = accountRepo;
            _mapper = mapper;
            _chatRepository = chatRepository;
            _hubContext = hubContext;

        }


        private string CreateToken(Account account)
        {

            List<Claim> claims = new List<Claim>()
            {
                new Claim("RoleID", account.RoleId),
                new Claim("AccountID", account.Id),
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds
                );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt;

        }

        public async Task<string> Login(LoginDTO request)
        {
            try
            {
                var user = await _accountRepo.checkuser(request.Email);
                if (user == null)
                    throw new Exception("USER IS NOT FOUND");
                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                    throw new Exception("INVALID PASSWORD");
                //if (!user.Status)
                //    throw new Exception("ACCOUNT WAS BANNED OR DELETED");
                var token = CreateToken(user);
                return token;
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }

        public async Task<Account> Registration(RegisterDTO request)
        {
            try
            {
                var r = new Account();
                if (request != null)
                {

                    var t = await _accountRepo.checkuser(request.Email);
                    if (t != null)
                    {
                        throw new Exception("UserName has been existted!");
                    }

                    r.Id = "AC" + Guid.NewGuid().ToString().Substring(0, 5);
                    r.UserName = request.Username;
                    r.Email = request.Email;
                    r.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);
                    r.IsActive = true;
                    r.RoleId = request.RoleId;

                    await _accountRepo.AddAccountAsync(r);

                    return r;
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }


        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDTO forgotPasswordRequest)
        {
            var user = await _accountRepo.checkuser(forgotPasswordRequest.Email);
            if (user == null)
            {
                return false;
            }

            var token = CreateToken(user);

            var callbackUrl = $"http://localhost:5174/resetpass?email={forgotPasswordRequest.Email}&token={token}"; ;
            var message = $"Please reset your password by clicking here:{callbackUrl}";

            await _emailService.SendEmailAsync(forgotPasswordRequest.Email, "Reset Password", message);

            return true;
        }

        public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var user = await _accountRepo.checkuser(email); ;
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return false;
            }

            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidAudience = _configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };

            try
            {
                var jwtTokenHandler = new JwtSecurityTokenHandler();
                var principal = jwtTokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

                if (validatedToken is JwtSecurityToken jwtToken)
                {
                    var userIdClaim = principal.FindFirst("AccountID")?.Value;
                    if (userIdClaim == user.Id.ToString())
                    {
                        user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
                        await _accountRepo.UpdateAccountAsync(user);

                        return true;
                    }
                    else
                    {
                        Console.WriteLine("UserIdClaim does not match.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid token.");
                }
            }
            catch (SecurityTokenException ex)
            {
                Console.WriteLine($"Security token exception: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while validating the token: {ex.Message}");
            }

            return false;
        }

        public async Task<List<ChatDTO>> ListInbox(string accountId, string withUser)
        {
            var user = await _accountRepo.FindByIdUserAsync(accountId);

            if (user == null)
            {
                return null;
            }

            // Get list chat by user id with user chat partner
            var chats = await _chatRepository.GetAllAsync();
            chats = chats
                .Where(c => (c.SenderId == user.Id && c.ReceiverId == withUser) || (c.SenderId == withUser && c.ReceiverId == user.Id))
                .Include(c => c.Receiver)
                .Include(c => c.Sender)
                .OrderBy(c => c.Timestamp);

            // Map Chat to ChatDTO
            var chatDTOs = _mapper.Map<List<ChatDTO>>(await chats.ToListAsync());

            return chatDTOs;
        }



        public async Task<List<AccountChatDTO>> ListChat(string accountId)
        {
            var user = await _accountRepo.FindByIdUserAsync(accountId);

            if (user == null)
            {
                return null;
            }

            // Get list chat by user id
            var chatPartners = _chatRepository.GetAllAsync().Result.Where(c => c.SenderId == user.Id || c.ReceiverId == user.Id)
             .Select(c => c.SenderId == user.Id ? c.ReceiverId : c.SenderId)
             .Distinct();

            // Get user chat partner
            var userChatPartners = _accountRepo.GetAllAsync().Result.Where(u => chatPartners.Contains(u.Id));

            // Map User to UserChatDTO
            var userChatDTOs = _mapper.Map<List<AccountChatDTO>>(await userChatPartners.ToListAsync());

            // Get the lastest message of each chat partner
            foreach (var userChatDTO in userChatDTOs)
            {
                var chat = await _chatRepository.GetAllAsync().Result.Where(c =>
                        (c.SenderId == user.Id && c.ReceiverId == userChatDTO.Id) || (c.SenderId == userChatDTO.Id && c.ReceiverId == user.Id))
                    .OrderByDescending(c => c.Timestamp).FirstOrDefaultAsync();

                if (chat != null)
                {
                    userChatDTO.LastMessage = chat.Content;
                    userChatDTO.LastMessageTime = chat.Timestamp;
                }
            }

            return userChatDTOs;
        }


        public async Task<bool> TryInbox(ChatInBoxDTO chatInBoxDTO, string userId, string message)
        {
            var user = await _accountRepo.FindByIdUserAsync(userId);

            if (user == null)
            {
                message = "Có lỗi trong quá trình xác thực tài khoản";
                return false;
            }

            // Find chat partner by id
            var chatPartner = await _accountRepo.FindByIdUserAsync(chatInBoxDTO.ToUser);

            if (chatPartner == null)
            {
                message = "Người dùng không tồn tại";
                return false;
            }

            try
            {
                // Map ChatInBoxDTO to Messages
                var chat = _mapper.Map<Messages>(chatInBoxDTO);

                // Set from and to
                chat.Id = "M" + Guid.NewGuid().ToString().Substring(0, 6);
                chat.SenderId = user.Id;
                chat.ReceiverId = chatPartner.Id;
                chat.Timestamp = DateTime.Now;
                chat.IsDelete = false;

                // Add chat to db
                await _chatRepository.AddAsync(chat);
                await _chatRepository.SaveAsync(); // Assuming SaveAsync() is an asynchronous method

                // Notify sender and receiver using SignalR
                await _hubContext.Clients.Group(chat.SenderId.ToString()).SendAsync("ReceiveMessage", "Bạn vừa gửi tin nhắn");
                await _hubContext.Clients.Group(chat.ReceiverId.ToString()).SendAsync("ReceiveMessage", "Có tin nhắn mới");

                message = "Gửi tin nhắn thành công";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Gửi tin nhắn thất bại: {ex.Message}";
                return false;
            }
        }

        public async Task<Account> DeleteAccount(string accountId)
        {
            try
            {
                var account = await _accountRepo.GetAccount(accountId);
                account.IsActive = false;
                account.DeleteAt = DateTime.UtcNow;
                await _accountRepo.UpdateAccountAsync(account);
                return account;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting account with Id {accountId}: {ex.Message}", ex);
            }
        }
        public async Task<Account> EnableAccount(string accountId)
        {
            try
            {
                var account = await _accountRepo.GetAccount(accountId);
                account.IsActive = true;
                account.DeleteAt = null;
                await _accountRepo.UpdateAccountAsync(account);
                return account;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error Enable account with Id {accountId}: {ex.Message}", ex);
            }
        }
        public async Task<Account> GetById(string accountId)
        {
            try
            {
                var account = await _accountRepo.GetAccount(accountId);
                return account;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving account with Id {accountId}: {ex.Message}", ex);
            }
        }

        public async Task<List<Account>> GetAll()
        {
            try
            {
                var account = await _accountRepo.GetAllAccount();
                return account;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving account: {ex.Message}", ex);
            }
        }

        public async Task<(bool Success, string Message)> TryInbox(ChatInBoxDTO chatInBoxDTO, string userId)
        {
            var user = await _accountRepo.FindByIdUserAsync(userId);

            if (user == null)
            {
                return (false, "Có lỗi trong quá trình xác thực tài khoản");
            }

            var chatPartner = await _accountRepo.FindByIdUserAsync(chatInBoxDTO.ToUser);

            if (chatPartner == null)
            {
                return (false, "Người dùng không tồn tại");
            }

            try
            {
                var chat = _mapper.Map<Messages>(chatInBoxDTO);

                chat.Id = "M" + Guid.NewGuid().ToString().Substring(0, 6);
                chat.SenderId = user.Id;
                chat.ReceiverId = chatPartner.Id;
                chat.Timestamp = DateTime.Now;
                chat.IsDelete = false;

                await _chatRepository.AddAsync(chat);
                await _chatRepository.SaveAsync();

                await _hubContext.Clients.Group(chat.SenderId.ToString()).SendAsync("ReceiveMessage", "Bạn vừa gửi tin nhắn");
                await _hubContext.Clients.Group(chat.ReceiverId.ToString()).SendAsync("ReceiveMessage", "Có tin nhắn mới");

                return (true, "Gửi tin nhắn thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Gửi tin nhắn thất bại: {ex.Message}");
            }
        }

        public async Task<Account> EditAccount( EditAccountDTO edit)
        {
          var Account = await _accountRepo.GetAccount(edit.Id);
            if (Account == null) {

                throw new Exception($" {edit.Id} khong ton tai:");

            }

            Account.UserName = edit.UserName;
            Account.FullName = edit.FullName;
            Account.Phone = edit.Phone;
            Account.DateOfBirth = edit.DateOfBirth;

           await _accountRepo.UpdateAccountAsync(Account);


            return Account;
        }



        public async Task<List<ChatOfAllAccountDTO>> ListAllChat(string accountId)
        {
            try
            {
                // Get all messages sent or received by the user
                var messages = await _chatRepository.GetAll();

                // Filter messages to only include those sent or received by the user
                var filteredMessages = messages
                    .Where(m => m.SenderId == accountId || m.ReceiverId == accountId)
                    .ToList();

                // Group messages by chat partner
                var chatPartnerIds = filteredMessages
                    .Select(m => m.SenderId == accountId ? m.ReceiverId : m.SenderId)
                    .Distinct()
                    .ToList();

                // Prepare the result list
                var result = new List<ChatOfAllAccountDTO>();

                foreach (var chatPartnerId in chatPartnerIds)
                {
                    // Get the chat partner's account information
                    var chatPartner = await _accountRepo.FindByIdUserAsync(chatPartnerId);

                    if (chatPartner != null)
                    {
                        // Get the last message exchanged with this chat partner
                        var lastMessage = filteredMessages
                            .Where(m => (m.SenderId == accountId && m.ReceiverId == chatPartnerId)
                                                                  ||
                                        (m.SenderId == chatPartnerId && m.ReceiverId == accountId))
                            .OrderByDescending(m => m.Timestamp)
                            .FirstOrDefault();

                        result.Add(new ChatOfAllAccountDTO
                        {
                            UserIdChat = chatPartner.Id,
                            FullName = chatPartner.UserName,
                            LastMessage = lastMessage?.Content ?? string.Empty,
                            LastMessageTime = lastMessage?.Timestamp ?? DateTime.MinValue
                        });
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving chat partners: {ex.Message}", ex);
            }
        }

        public async Task<Account> EditImageAccount(EditAccountImageDTO edit)
        {
            var Account = await _accountRepo.GetAccount(edit.Id);
            if (Account == null)
            {


                
                 Result.Failure(Result.CreateError("Filter", "Filter not found"));

            }

            
            Account.Avatar = edit.Avatar;

            await _accountRepo.UpdateAccountAsync(Account);


            return Account;
        }
    }
}