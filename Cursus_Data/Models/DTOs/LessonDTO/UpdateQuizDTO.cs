using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.LessonDTO
{
    public class UpdateQuizDTO
    {
        [Required]
        [MaxLength(50)]
        public string Id { get; set; }
        public string QuizzName { get; set; }

    }
}
