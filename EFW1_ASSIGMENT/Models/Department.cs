using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFW1_ASSIGMENT.Models
{
    public class Department
    {
        [Key]
        public int Dep_Id { get; set; }
        [MaxLength(50)]
        public string? Name { get; set; }
        public DateTime HiringDate { get; set; }
        public int Ins_ID { get; set; }
    }
}
