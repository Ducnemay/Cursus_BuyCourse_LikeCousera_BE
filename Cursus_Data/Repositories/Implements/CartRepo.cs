using AutoMapper;
using Cursus.Models;
using Cursus_Api.Context;
using Cursus_Data.Models.DTOs.CartDTO;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Implements
{
    public class CartRepo : ICartRepo
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public CartRepo(ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task AddItemCart(CartDetail cartDetail)
        {
            _dbContext.CartDetails.Add(cartDetail);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteItemCart(CartDetail cartDetail)
        {
            _dbContext.CartDetails.Remove(cartDetail);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteCart(string accountId)
        {
             await _dbContext.CartDetails.Where(c=>c.AccountId==accountId).ExecuteDeleteAsync();
        }
        public async Task<List<CartDetailDTO>> getCart(string accountId)
        {
             var cartDetail = await _dbContext.CartDetails.Include(c=>c.Course).Where(c=>c.AccountId == accountId).ToListAsync();
            return _mapper.Map<List<CartDetailDTO>>(cartDetail);
        }
        public async Task<CartDetail> getItemCart(string cartDetailId)
        {
            return await _dbContext.CartDetails.FirstOrDefaultAsync(c => c.Id == cartDetailId);
        }
        public async Task<CartDetail> getItemCartExist(string accountId )
        {
            return await _dbContext.CartDetails.FirstOrDefaultAsync(c => c.AccountId == accountId);
        }
        public async Task<CartDetail> GetCartDetail(string accountId,string courseId)
        {
            return await _dbContext.CartDetails
                        .FirstOrDefaultAsync(cd => cd.AccountId == accountId && cd.CourseId == courseId);

        }
    }
}
