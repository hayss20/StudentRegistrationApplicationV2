using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class frmStudentRegistration : Form
    {
        public frmStudentRegistration()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            ArrayList Program = new ArrayList();
            Program.Add("Bachelor of Science in Computer Science");
            Program.Add("Bachelor of Science in Information Technology");
            Program.Add("Bachelor of Science in Information Systems");
            Program.Add("Bachelor of Science in Computer Engineering");
            foreach (String list in Program)
            {
                program.Items.Add(list);
            }

            String[] Date = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            foreach (String Datelist in Date)
            {
                month.Items.Add(Datelist);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String last = lname.Text;
            String first = fname.Text;
            String mid = mname.Text;

            String days = day.Text;
            String mon = month.Text;
            String years = year.Text;

            String course = program.Text;

            String gender = "";

            if (radioButton1.Checked)
            {
                gender = "Male";
            }
            else if (radioButton2.Checked) 
            {
                gender = "Female";
            }
            MessageBox.Show("Name: " + first + " " + mid + " " + last + "\nGender: " + gender + "\nDate: " + days + "/" + mon + "/" + years + "\nProgram: " + course);
            
            

        }

        private void year_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
