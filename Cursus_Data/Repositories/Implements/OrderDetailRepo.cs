using AutoMapper;
using Cursus_Api.Context;
using Cursus_Data.Models.DTOs.OrderDetailDTO;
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
    public class OrderDetailRepo : IOrderDetailRepo
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public OrderDetailRepo(ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<List<GetOrderDetailDTO>> GetOrderDetails(string orderId)
        {
             var list = await _dbContext.OrderDetails.Include(o=>o.Course).Where(o => o.OrderId == orderId).ToListAsync();
            return _mapper.Map<List<GetOrderDetailDTO>>(list);
        }
        public async Task<OrderDetail?> GetOrderDetail(string orderDetailId)
        {
            return await _dbContext.OrderDetails.FirstOrDefaultAsync(o => o.OrderDetailId == orderDetailId);
        }
        public async Task AddOrderDetail(OrderDetail orderDetail)
        {
            _dbContext.OrderDetails.Add(orderDetail);
             await _dbContext.SaveChangesAsync();
        }
        public async Task UpdateOrderDetail(OrderDetail orderDetail) {
            _dbContext.OrderDetails.Update(orderDetail);
            await _dbContext.SaveChangesAsync();
        }
        
    }
}
