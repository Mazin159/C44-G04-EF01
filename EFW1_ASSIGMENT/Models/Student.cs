using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFW1_ASSIGMENT.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Column(TypeName = "nvarchar")]
        [Length(5,50)]    
        public string? FName { get; set; }
        [MaxLength(50)]
        public string LName { get; set; }
        public string Address { get; set; }
        [Range(18,60)]
        public int Age { get; set; }

        public int Dep_ID { get; set; }

    }
}
