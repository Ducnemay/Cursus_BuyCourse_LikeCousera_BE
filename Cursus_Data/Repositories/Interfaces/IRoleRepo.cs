using Cursus.DTOs.RoleDTO;
using Cursus.Models;

namespace Cursus.Repositories.Interfaces
{
    public interface IRoleRepo
    {
        Task<List<Role>> GetAllRoles();
        //Task<Role> CreateRole(CreateRole create);
        Task AddInstructorAsync(Role role);

    }
}
