using Cursus.DTOs.RoleDTO;
using Cursus.Models;
using Cursus.Repositories.Interfaces;
using Cursus_Api.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Cursus.Repositories.Services
{
    public class RoleRepo : IRoleRepo
    {
        private readonly IConfiguration _configuration;

        private readonly ApplicationDbContext _context;

        public RoleRepo(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task AddInstructorAsync(Role role)
        {
            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();
        }

        //public async Task<Role> CreateRole(CreateRole create)
        //{
        //    try
        //    {

        //            var role = new Role
        //            {
        //                Id = "Role" + Guid.NewGuid().ToString().Substring(0, 2),
        //                RoleName = create.RoleName,
        //                IsActive = true,
        //                CreateAt = DateTime.Now,

        //            };

        //            await _context.Roles.AddAsync(role);
        //            await _context.SaveChangesAsync();

        //            return role;
        //    }
        //    catch (Exception e)
        //    {
        //        throw new Exception(e.Message);
        //    }
        //}

        public async Task<List<Role>> GetAllRoles()
        {
            try
            {
                var y = await this._context.Roles.ToListAsync();
                return y;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }
        }
    }
}
