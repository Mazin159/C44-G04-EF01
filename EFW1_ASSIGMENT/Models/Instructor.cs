using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFW1_ASSIGMENT.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string?  Name { get; set; }
        [DataType(DataType.Currency)]
        public decimal Bouns { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        public string Address { get; set; }
        public decimal HourRate { get; set; }
        public int Dept_ID { get; set; }
    }
}
