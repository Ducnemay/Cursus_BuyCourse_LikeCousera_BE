using Azure.Core;
using Cursus_Bussiness.Enum;
using Cursus_Data.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class Course:BaseEntity
    {
        public Course()
        {
            CourseOfAccounts = new HashSet<CourseOfAccount>();
            Reviews = new HashSet<Review>();
        }
        [Required]
        [MaxLength(50)]
        public string Id { get; set; }
        [Required]
        public string AccountId { get; set; }
        [Required]
        public string CategoryId { get; set; }
        [Required]

        public decimal Pricing { get; set; }
        [Required]
        [MaxLength(100)]
        public string CourseName { get; set; } = null!;
        [Required]
        [MaxLength(200)]
        public string? CourseDescription { get; set; }
        [MaxLength]
        public string? Certificate{ get; set; }
        public string?  Poster {  get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public string? ReasonReject { get; set; }

        public virtual ICollection<CourseOfAccount> CourseOfAccounts { get; set; }
        public virtual ICollection<CartDetail> CartDetails { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Lesson> Lessons { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; } = null!;
        [ForeignKey("AccountId")]

        public Account Account { get; set; } = null!;
    }
}
