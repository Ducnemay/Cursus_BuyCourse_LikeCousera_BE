using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.AccountDTO
{
    public class EditAccountDTO
    {

        public string Id { get; set; }
        public string? UserName { get; set; }


       

       
        public string? FullName { get; set; }

        
       

       
        public string? Phone { get; set; }

        public DateTime? DateOfBirth { get; set; }






    }
}
