using Cursus.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.Entities
{
    public class Lesson:BaseEntity
    {
     
        [Required]
        [MaxLength(50)]
        public string Id { get; set; }
        [Required]
        public string CourseId { get; set; }
        public string LessonName { get; set; }
        public string? Video { get; set; }
        public string? file { get; set; }


        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
    }
}
