using Cursus.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


namespace Cursus_Data.Models.Entities { 

    public class Messages:BaseEntity
    {
        [Key]
        public string  Id { get; set; }
        public string SenderId { get; set; }
        public Account Sender { get; set; }

        public string ReceiverId { get; set; }
        public Account Receiver { get; set; }

        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsDelete { get; set; }

    }
}
