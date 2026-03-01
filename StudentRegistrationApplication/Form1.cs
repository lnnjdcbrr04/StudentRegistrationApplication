using System;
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

        private void frmStudentRegistration_Load(object sender, EventArgs e)
        {
            
            for (int i = 1; i <= 31; i++)
            {
                cmbDay.Items.Add(i);
            }

           
            for (int i = 1; i <= 12; i++)
            {
                cmbMonth.Items.Add(i);
            }

         
            int currentYear = DateTime.Now.Year;
            for (int i = 1900; i <= currentYear; i++)
            {
                cmbYear.Items.Add(i);
            }

            
            cmbDay.Text = "-Day-";
            cmbMonth.Text = "-Month-";
            cmbYear.Text = "-Year-";
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string lastName = txtLastName.Text;
            string firstName = txtFirstName.Text;
            string middleName = txtMiddleName.Text;

         
            string gender = "";
            if (rbMale.Checked)
                gender = "Male";
            else if (rbFemale.Checked)
                gender = "Female";
            else
                gender = "Not specified";

            
            string day = cmbDay.SelectedItem?.ToString();
            string month = cmbMonth.SelectedItem?.ToString();
            string year = cmbYear.SelectedItem?.ToString();

      
            if (lastName == "" || firstName == "" || middleName == "" ||
                day == null || month == null || year == null)
            {
                MessageBox.Show("Please complete all required fields.");
                return;
            }

            string message = "Student Name: " + firstName + " " + middleName + " " + lastName +
                             "\nGender: " + gender +
                             "\nDate of birth: " + day + "/" + month + "/" + year;

            MessageBox.Show(message, "Student Information");
        }
    }
}
