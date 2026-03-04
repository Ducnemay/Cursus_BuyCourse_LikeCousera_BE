using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Cursus_Data.Models.Entities;

namespace Cursus.Models
{
    public class Account:BaseEntity
    {
        public Account()
        {
            CourseOfAccounts = new HashSet<CourseOfAccount>();
            Reviews = new HashSet<Review>();
        }

        [Required]
        [MaxLength(50)]
        public string Id { get; set; }

        [Required]
        public string RoleId { get; set; }

        [Required]
        [MaxLength(50)]
        public string? UserName { get; set; }


        public string? Password { get; set; }

        [MaxLength(50)]
        public string? FullName { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(15)]
        public string? Phone { get; set; }

        public DateTime?  DateOfBirth { get; set; }
        public string? Avatar { get; set; }


        // Navigation property
        [ForeignKey("RoleId")]
        public Role Role { get; set; } = null!;

        public virtual ICollection<CourseOfAccount> CourseOfAccounts { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Course> Courses { get; set; }
        public virtual ICollection<CartDetail> CartDetails { get; set; }

        public virtual ICollection<Messages> SentMessages { get; set; } = new List<Messages>();
        public virtual ICollection<Messages> ReceivedMessages { get; set; } = new List<Messages>();
    }
}

