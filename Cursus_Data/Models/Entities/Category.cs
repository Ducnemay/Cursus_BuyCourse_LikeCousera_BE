using System.ComponentModel.DataAnnotations;

namespace Cursus.Models
{
    public class Category:BaseEntity
    {
        public Category()
        {
            Courses = new HashSet<Course>();
        }
        [Required]
        [MaxLength(50)]
        public string Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string? CategoryDescription { get; set; }
     
        public ICollection<Course> Courses { get; set; }
    }
}
