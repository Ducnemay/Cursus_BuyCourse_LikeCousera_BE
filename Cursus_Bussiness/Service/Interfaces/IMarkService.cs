using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus_Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Bussiness.Service.Interfaces
{
   public interface IMarkService
    {
        Task<Mark> GetById(string id);
        Task<List<Mark>> GetAll();
        Task<Mark> Delete(string id);
        Task<Mark> Enable(string id);
        Task<Mark> Update(Mark updatedMark);
        Task<MarkDTO> Create(MarkDTO markDTO, string studentId, string id);
        Task<Mark> CalculateMark(string quizId, string studentId);
        Task<Mark> CheckMark(string accountId, string quizId);
       

    }
}
