using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Model;

namespace TaskManagement.Model
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        [Required]
        public string UName { get; set; }
        [Required]
        public string UPassword { get; set; }
        [Required]
        public string UEmail { get; set; }
        public string URole { get; set; }
        public virtual ICollection<Tasks> Tasks { get; set; }
     
    }
}
