using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Application.Model
{
    public class Student
    {
       public int Id { get; set; }
        public string StuName { get; set; }
        public decimal Marks { get; set; }

        public override string ToString()
        {
            return $"Student  : [ Id : {Id}, Name  : {StuName}, Marks : {Marks}]";
        }
    }
}
