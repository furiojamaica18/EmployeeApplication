using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNamespace;

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btncompute_Click(object sender, EventArgs e)
        {
            string firstName = txtfn.Text;
            string lastName = txtln.Text;
            string department = txtdep.Text;
            string jobTitle = txtjob.Text;
            double ratePerHour = Convert.ToDouble(txtrph.Text);
            int totalHoursWorked = Convert.ToInt32(txtthw.Text);

            PartTimeEmployee employee = new PartTimeEmployee(firstName, lastName, department, jobTitle);
            employee.computeSalary(totalHoursWorked, ratePerHour);

            lblfnres.Text = employee.FirstName;
            lblLnres.Text = employee.LastName;
            lblbsres.Text = employee.getSalary().ToString();

        }
    }
}
