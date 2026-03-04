using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class History:BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Id { get; set; }
        [Required]
        public string PaymentId { get; set; }
        [Required]
        public DateTime? Day { get; set; }
        public decimal Pricing { get; set; }
        [ForeignKey("PaymentId")]
        public Payment payment { get; set; } = null!;
    }
}
