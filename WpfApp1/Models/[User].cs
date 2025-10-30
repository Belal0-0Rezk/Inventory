using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    public  class User
    {
        [Key]
        public int UserID { get; set; }
        [Required]  
        public string Role { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
         public int Password { get; set; }
        [Required]
         public string Name { get; set; }
            
    }
}
