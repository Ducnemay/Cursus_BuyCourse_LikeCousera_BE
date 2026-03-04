using Cursus_Data.Models.DTOs.CourseDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.CartDTO
{
    public class CartDetailDTO
    {
        public string Id { get; set; }  
        public string AccountId { get; set; }
        public GetCourseDTO course { get; set; }
    }
}
