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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            studentListBox.DataSource = Students.GetStudents();
        }

        private void AboutProgramButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Студенческая база\nВерсия 1.0\n\nРазработано:\nГруппа бв521\n2025 г.", "О программе", MessageBoxButtons.OK);
        }

        private void changeColourButton_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                studentListBox.BackColor = dlg.Color;
            }
        }

        private void addStudentButton_Click(object sender, EventArgs e)
        {
            Student student = new Student();
            AddStudentForm addStudentForm = new AddStudentForm();
            addStudentForm.ShowDialog();
        }

        private void redactStudentButton_Click(object sender, EventArgs e)
        {
            Student student = studentListBox.SelectedItem as Student;
            AddStudentForm addStudentForm = new AddStudentForm(student);
            addStudentForm.ShowDialog();
        }
    }
}
