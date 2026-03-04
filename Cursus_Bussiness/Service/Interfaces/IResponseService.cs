using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
    public interface IResponseService
    {
        Task<Response> GetById(string id);
        Task<List<Response>> GetAll();
        Task<Response> Delete(string id);
        Task<Response> Enable(string id);
        /*Task<Response> Update(Response updatedResponse);*/
        Task<ResponseDTO> Create( string studentId, string questionId, string answerId,string quizId);
    }
}
