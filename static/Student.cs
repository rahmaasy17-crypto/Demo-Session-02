using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo02.Static
{
    internal class Student
    {
        public static int TotalStudents = 0; //shared by all
        public string Name { get; set; }
        public int Id { get; set; }

        public Student(string name)
        {
            TotalStudents++;
            Id = TotalStudents;
            Name = name;
        }
    }
}

