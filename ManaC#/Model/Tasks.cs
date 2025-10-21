using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Model
{
    public class Tasks
    {
        [Key]
        public int TaskID { get; set; }
        public string Title { get; set; }
        public string TDescription { get; set; }
        public string TStatus { get; set; }
        [Column("TDate")]
        public DateTime DueDate { get; set; }
        [ForeignKey("User")]
        public int usid { get; set; }
        public virtual User User { get; set; }
        [NotMapped]
        public string EmployeeName => User?.UName;
    }
}