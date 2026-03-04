using Cursus_Data.Models.DTOs.LessonDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.CourseDTO
{
    public class CourseDTO
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseDescription { get; set; }
        public List<LessonsDTO> Lessons { get; set; }
    }
}
