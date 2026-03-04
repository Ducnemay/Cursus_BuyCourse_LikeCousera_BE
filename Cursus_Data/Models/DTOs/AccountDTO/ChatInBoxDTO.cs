using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.AccountDTO
{
    public class ChatInBoxDTO
    {
        public string ToUser { get; set; }

        public string Content { get; set; } = null!;
    }
}
