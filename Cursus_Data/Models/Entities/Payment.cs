using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class Payment : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string PaymentId { get; set; } = null!;
        [Required]
        public string OrderId { get; set; }=null!;
        public string TransactionCode { get; set; }
        public DateTime? VnpTransDate { get; set; }
        public bool? Status { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; } = null!;
        [Required]
        public decimal Amount { get; set; }

    }
}
