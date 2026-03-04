using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Models
{
    public class Student
    {
        public int Id { get; set; }   

        public string StudentId { get; set; }
        public string FullName { get; set; }
        public string Course { get; set; }
        public int YearLevel { get; set; }
    }
}
