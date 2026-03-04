using Cursus_Data.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class Answer:BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Id { get; set; }
        [Required]
        public string QuestionId { get; set; }
        public string AnswerName { get; set; }
        public bool? True_False { get; set; }
       
        [ForeignKey("QuestionId")]
        public Question Question { get; set; } = null!;
        public virtual ICollection<Response> Responses { get; set; }
    }
}
