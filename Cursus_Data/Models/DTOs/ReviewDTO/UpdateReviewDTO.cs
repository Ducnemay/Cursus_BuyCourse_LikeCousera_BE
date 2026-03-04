using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.ReviewDTO
{
    public class UpdateReviewDTO
    {
        [Required]
        public string Id { get; set; }
        public string? ReviewMessage { get; set; }
        public double? Rating { get; set; }
    }
}
