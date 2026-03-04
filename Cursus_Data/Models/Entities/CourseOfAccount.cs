using Cursus_Data.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class CourseOfAccount:BaseEntity
    {
        [Required]
        [MaxLength(50)]
        [Key]
        public string Id { get; set; }
        [Required]
        public string AccountId { get; set; } = null!;
        [Required]
        public string CourseId { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        [ForeignKey("AccountId")]
        public virtual Account Account { get; set; } = null!;
        
        [ForeignKey("CourseId")]

        public virtual Course Course { get; set; } = null!;
        public virtual ICollection<Mark> Marks { get; set; }
        public virtual ICollection<Response> Responses { get; set; }

    }
}
