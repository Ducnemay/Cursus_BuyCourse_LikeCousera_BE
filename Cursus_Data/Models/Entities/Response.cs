                                     using Cursus.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.Entities
{
    public class Response : BaseEntity
    {
        [Key]
        public string Id { get; set; }
        public string StudentId { get; set; }
        public string QuestionId { get; set; }
        public string AnswerId { get; set; }
        public string QuizId { get; set; }
    
        public CourseOfAccount student { get; set; }
        public Question Question { get; set; }
        public Answer Answer { get; set; }
        public Quiz Quiz { get; set; }
    }
}
