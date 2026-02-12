using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalaryCalculator_REYES_NIS201
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtHours.Clear(); 
            txtRate.Clear(); 
            txtSalary.Clear(); 
            txtHours.Focus();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double hours = Convert.ToDouble(txtHours.Text); 
                double rate = Convert.ToDouble(txtRate.Text); 
                double grossSalary = hours * rate;

                txtSalary.Text = grossSalary.ToString("F2");
            }
            catch {
                MessageBox.Show("Please enter valid numeric values.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
