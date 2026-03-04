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
    public class CartDetail:BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string Id { get; set; }
        public string AccountId { get; set; }
        public string CourseId { get; set; }


        [ForeignKey("AccountId")]
        public Account Account { get; set; } = null!;
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
    }
}
