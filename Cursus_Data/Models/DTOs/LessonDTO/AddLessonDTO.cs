using Cursus.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.LessonDTO
{
    public class AddLessonDTO
    {
        [Required]
        public string LessonName { get; set; }




    }
}
