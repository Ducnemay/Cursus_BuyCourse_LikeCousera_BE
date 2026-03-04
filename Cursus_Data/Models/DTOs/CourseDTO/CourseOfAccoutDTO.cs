using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.CourseDTO
{
    public class CourseOfAccoutDTO
    {
        [Required]
        public string Id { get; set; } = null!;

        public string CourseId { get; set; } = null!;

        [Required]
        public string AccountId { get; set; } = null!;
       

    }
}
