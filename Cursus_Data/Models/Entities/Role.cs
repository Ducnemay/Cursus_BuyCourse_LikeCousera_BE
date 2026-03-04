using System.ComponentModel.DataAnnotations;

namespace Cursus.Models
{
    public class Role :BaseEntity
    {
        public Role()
        {
            Accounts = new HashSet<Account>();
        }
        [MaxLength(50)]
        public string Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; }


        // Navigation property
        public ICollection<Account> Accounts { get; set; }
    }
}
