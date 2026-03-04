using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class Review:BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Id { get; set; } = null!;
        [Required]
        public string AccountId { get; set; } = null!;
        [Required]
        public string CourseId { get; set; } = null!;
        [Required]
        public string? ReviewMessage { get; set; }
        public string? ReplyMessage { get; set; }
        public double? Rating { get; set; }
        public DateTime? ReviewDate { get; set; }
       
        [ForeignKey("AccountId")]
        public virtual Account Account { get; set; } = null!;
        [ForeignKey("CourseId")]

        public virtual Course Course { get; set; } = null!;
    }
}
