using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDataBase
{
    public static class Students
    {
        private static BindingList<Student> students;
        public static BindingList<Student> GetStudents()
        {
            if (students == null)
                students = new BindingList<Student>()
                {
                    new Student()
                    {
                         LastName = "Иванов",
                         FirstName = "Иван",
                         Age = 19,
                         Group = "ПИ-101",
                         PhotoPath = ""
                    },
                    new Student()
                    {
                         LastName = "Петрова",
                        FirstName = "Анна",
                        Age = 20,
                        Group = "ПИ-101",
                        PhotoPath = ""
                    }
                };
            return students;
        }
    }

}
