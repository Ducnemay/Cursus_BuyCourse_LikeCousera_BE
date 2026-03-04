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
    public class OrderDetail:BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string OrderDetailId { get; set; }
        public string OrderId { get; set; }
        public string CourseId { get; set; }
        [Required]
        public decimal Total { get; set; }
        [Required]
        public bool isPayout { get; set; }
        [ForeignKey("OrderId")]
        public Order? Order { get; set; } 
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
    }
}
