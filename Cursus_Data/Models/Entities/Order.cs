using Cursus_Data.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursus.Models
{
    public class Order:BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string OrderId { get; set; }
        [Required]
        public string AccountId { get; set; }
        [Required]
        public decimal Total { get; set; }
        public bool Status { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        [ForeignKey("AccountId")]
        public Account Account { get; set; } = null!;
    }
}
