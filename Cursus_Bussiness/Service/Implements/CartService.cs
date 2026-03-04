using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus_Bussiness.Service.Interfaces;
using Cursus_Data.Models.DTOs.CartDTO;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Implements
{
    public class CartService : ICartService
    {
        private readonly ICartRepo _repo;
        private readonly ICourseRepo _courseRepo;
        private readonly IAccountRepo _accountRepo;
        private readonly ICourseOfAccountRepo _courseOfAccountRepo;

        public CartService(ICartRepo repo, ICourseRepo courseRepo, IAccountRepo accountRepo, ICourseOfAccountRepo courseOfAccountRepo)
        {
            _repo = repo;
            _courseRepo = courseRepo;
            _accountRepo = accountRepo;
            _courseOfAccountRepo = courseOfAccountRepo;
        }
        public async Task<string> AddItemCart(string accountId, string courseId)
        {
            try
            {
                // Check if account exists
                var checkAccount = await _accountRepo.GetAccount(accountId);
                if (checkAccount == null)
                {
                    return $"Account with ID {accountId} not found.";
                }

                // Check if course exists
                var checkCourse = await _courseRepo.GetByID<Course>(courseId);
                if (checkCourse == null)
                {
                    return $"Course with ID {courseId} not found.";
                }

                // Check if the account is the creator of the course
                if (checkCourse.AccountId == accountId)
                {
                    return $"Account with ID {accountId} is the creator of the course and cannot add it to the cart.";
                }
           
                // Check if the course has already been added to the cart by the account
                var existingCartDetail = await _repo.GetCartDetail(accountId, courseId);
                if (existingCartDetail != null)
                {
                    return $"Course with ID {courseId} is already added to the cart for Account ID {accountId}.";
                }

                // Add new item to cart
                var newCartDetail = new CartDetail
                {
                    AccountId = accountId,
                    CourseId = courseId,
                    Id = Guid.NewGuid().ToString(),
                };

                await _repo.AddItemCart(newCartDetail);
                return "Item added to cart successfully.";
            }
            catch (Exception ex)
            {
                return $"An error occurred: {ex.Message}";
            }
        }

        public async Task<bool> DeleteItemCart(string CartDetailId)
        {
            var item = await _repo.getItemCart(CartDetailId);
            if(item != null)
            {
                await _repo.DeleteItemCart(item);
                return true;
            }
            return false;
        }
        public async Task<bool> DeleteCart(string accountId)
        {
            var checkAccount = await _accountRepo.GetAccount(accountId);
            if (checkAccount != null)
            {
                await _repo.DeleteCart(accountId);
                return true;
            }
            return false;
        }
        public async Task<List<CartDetailDTO>> GetCartDetails(string accountId)
        {
            return await _repo.getCart(accountId);
        }
        public async Task<CartDetail> GetCartDetail(string cartDetailId)
        {
            return await _repo.getItemCart(cartDetailId);
        }
    }
}
