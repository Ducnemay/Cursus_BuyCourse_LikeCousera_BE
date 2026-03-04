using Cursus.Models;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.ReviewDTO
{
    public class LessonAndQuiz
    {
        public Lesson Lesson { get; set; }
        public Quiz Quiz { get; set; }
    }
}
