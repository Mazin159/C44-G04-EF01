using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFW1_ASSIGMENT.Models
{
    public class Stud_Course
    {
        public int Stud_CourseId { get; set; }
        public int Course_ID { get; set; }
        [Range(0,100)]
        public decimal Grade { get; set; }
    }
}
