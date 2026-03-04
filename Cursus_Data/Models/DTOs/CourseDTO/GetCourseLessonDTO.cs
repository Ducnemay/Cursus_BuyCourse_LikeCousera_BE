using Cursus.Models;
using Cursus_Data.Models.DTOs.LessonDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.CourseDTO
{
    public class GetCourseLessonDTO
    {
        public string AccountId { get; set; }
        public List<CourseDTO> Courses { get; set; }
    }
}
