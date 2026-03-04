using Cursus_Data.Models.DTOs.CourseDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.OrderDetailDTO
{
    public class GetOrderDetailDTO
    {
        public string OrderDetailId { get; set; }
        public string OrderId { get; set; }
        public GetCourseDTO Course { get; set; }
        public bool isPayout { get; set; }

    }
}
