using Cursus_Data.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class Quiz:BaseEntity
    {
        public Quiz()
        {
            Questions = new HashSet<Question>();
        }
        [Required]
        [MaxLength(50)]
        public string Id { get; set; }
        [Required]
        public string CourseId { get; set; }
        [Required]
        public string LessonId { get; set; }
        public string QuizzName { get; set; }
        public float? Mark { get; set; }
        
        [ForeignKey("LessonId")]
        public Lesson Lesson { get; set; } = null;
        public ICollection<Question> Questions { get; set; }
        public ICollection<Mark> Marks { get; set; }
        public ICollection<Response> Responses { get; set; }
        //test

    }
}
