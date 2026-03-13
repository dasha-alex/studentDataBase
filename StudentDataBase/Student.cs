using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDataBase
{
    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Group { get; set; }
        public string PhotoPath { get; set; }

        public string FullName => $"{LastName} {FirstName}";

        public override string ToString()
        {
            return $"{LastName} {FirstName} ({Group})";
        }
    }
}
