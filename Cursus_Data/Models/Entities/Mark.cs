using Cursus.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.Entities
{
    public class Mark:BaseEntity
    {
        public string Id { get; set; }
        public string StudentId { get; set; }
        public string QuizId { get; set; }
        public decimal Score { get; set; }
        public CourseOfAccount Student { get; set; }
        public Quiz Quiz { get; set; }

    }
}
