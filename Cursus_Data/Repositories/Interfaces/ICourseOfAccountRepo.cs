using Cursus.Models;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Repositories.Interfaces
{
    public interface ICourseOfAccountRepo
    {
        Task<bool> check(string accountId, string courseId);
        Task <CourseOfAccount> GetById (string id);

    }
}
