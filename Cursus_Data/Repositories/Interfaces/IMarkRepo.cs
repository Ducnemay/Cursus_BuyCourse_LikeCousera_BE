using Cursus.Models;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface IMarkRepo
    {
        Task<Mark> GetMark(string id);
        Task<List<Mark>> GetAllMark();
        Task UpdateMark(Mark mark);
        Task CreateMark(Mark mark);
        Task<Mark> CheckMark(string studentId, string quizId);
    }
}
