using Cursus.Models;
using Cursus_Data.Models.Entities;
using Cursus_Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface IChatRepository: IBaseRepository<Messages>
    {
        Task<List<Messages>> GetAll();
        Task<Messages> GetAccount(string id);


    }
}
