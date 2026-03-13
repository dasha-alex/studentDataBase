using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentDataBase
{
    public partial class AddStudentForm : Form
    {
        Student student;
        public AddStudentForm()
        {
            InitializeComponent();
        }

        public AddStudentForm(Student new_student)
        {
            InitializeComponent();
            student = new_student;

            textBox_name.Text = student.FirstName;
            textBox_Surname.Text = student.LastName;
            numericUpDown_Age.Value = student.Age;
            comboBox_Group.Text = student.Group;
            pictureBox1.ImageLocation = student.PhotoPath;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (student == null)
            {
                Student st = new Student()
                {

                    FirstName = textBox_name.Text,
                    LastName = textBox_Surname.Text,
                    Age = Convert.ToInt32(numericUpDown_Age.Value),
                    Group = comboBox_Group.Text,
                    PhotoPath = pictureBox1.ImageLocation
                };
                Students.GetStudents().Add(st);
            }
            else
            {
                student.FirstName = textBox_name.Text;
                student.LastName = textBox_Surname.Text;
                student.Age = Convert.ToInt32(numericUpDown_Age.Value);
                student.Group = comboBox_Group.Text;
                student.PhotoPath = pictureBox1.ImageLocation;

            }
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
