using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.CourseDTO
{
    public class AddCourseDTO
    {
    
        [Required]

        public string CourseName { get; set; } = null!;

        [Required]
        public decimal Pricing { get; set; }
       
        [Required]
        public string? CourseDescription { get; set; }

    

    }
}
