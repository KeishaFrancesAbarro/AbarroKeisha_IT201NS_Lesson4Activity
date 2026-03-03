using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AbarroKeisha_IT201NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblEmployeeStatus_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblOthers_Click(object sender, EventArgs e)
        {

        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox23_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void txtRateHour1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double ratePerHour = Convert.ToDouble(txtRateHour1.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid input");
                groupBox1.Focus();
            }
        }

        private void txtRateHour3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double otherRate = double.Parse(txtRateHour3.Text);

            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid input");
                txtRateHour3.Clear();
                txtRateHour3.Focus();
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeNumber.Text) ||
                string.IsNullOrWhiteSpace(txtRateHour1.Text) ||
                string.IsNullOrWhiteSpace(txtRateHour2.Text))
            {
                MessageBox.Show("All required fields must be filled out before calculating.", "Validation Error");
            }
            else
            {
                try
                {
                    // Calculation logic goes here
                    double grossIncome = Convert.ToDouble(txtRateHour1.Text) * Convert.ToDouble(txtRateHour2.Text);
                    txtGrossIncome.Text = grossIncome.ToString("N2");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }


        }
    }