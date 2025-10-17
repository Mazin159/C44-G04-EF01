using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFW1_ASSIGMENT.Models
{
    public class Course
    {
        [Key]
        public int ID { get; set; }
        [DataType(DataType.Duration)]
        public int Duration { get; set; }
        [MaxLength(50)]
        public string? Name { get; set; }
        public string Description { get; set; }
        public int Top_ID { get; set; }
    }
}
