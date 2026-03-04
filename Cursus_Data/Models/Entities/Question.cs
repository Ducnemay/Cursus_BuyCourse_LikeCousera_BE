using Cursus_Data.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class Question:BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Id { get; set; } = null!;
        [Required]
        public string QuizId { get; set; } = null!;
        [Required]
        public string QuestionName { get; set; } = null!;
      
        [ForeignKey("QuizId")]
        public Quiz Quiz { get; set; } = null!;
        public virtual ICollection<Response> Responses { get; set; }
    }
}
