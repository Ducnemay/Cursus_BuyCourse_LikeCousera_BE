using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.CourseDTO
{
    public class GetCourseDTO 

    {

        [Required]
        public string Id { get; set; }
        [Required]
        public decimal Pricing { get; set; }
        [Required]

        public string CourseName { get; set; } = null!;
        [Required]
        public string? CourseDescription { get; set; }

        [Required]
        public String? Poster {  get; set; }
        public string AccountId { get; set; }
        public string CategoryId { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? UpdateAt { get; set; }

        public DateTime? DeleteAt { get; set; }

        public string AccountUsername { get; set; }
        public string CategoryName { get; set; }

    }
}
