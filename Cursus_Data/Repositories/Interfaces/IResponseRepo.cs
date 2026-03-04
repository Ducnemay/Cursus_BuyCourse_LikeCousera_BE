using Cursus.Models;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface IResponseRepo
    {
        Task<Response> GetResponse(string id);
        Task<List<Response>> GetAllResponse();
        Task UpdateResponse(Response response);
        Task CreateResponse(Response response);
        Task<List<Response>> GetAllResponseByStudentIdAndQuizId(string studentId, string quizId);
    }
}
