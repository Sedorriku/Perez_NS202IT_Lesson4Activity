using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        double GrossIncome;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Basic Pay
                double ratePerHour = double.Parse(txtRatePerHour.Text);
                double hoursWorked = double.Parse(txtHoursCutoff.Text);
                double basicIncome = ratePerHour * hoursWorked;
                txtIncomePerCutoff.Text = basicIncome.ToString("N2");

                // Honorarium
                double honorariumRate = double.Parse(txtHonRate.Text);
                double honorariumHours = double.Parse(txtHonHours.Text);
                double totalHonorarium = honorariumRate * honorariumHours;
                txtTotalHonorarium.Text = totalHonorarium.ToString("N2");

                // Other Income
                double otherRate = double.Parse(txtOtherRate.Text);
                double otherHours = double.Parse(txtOtherHours.Text);
                double totalOtherIncome = otherRate * otherHours;
                txtTotalOtherIncome.Text = totalOtherIncome.ToString("N2");

                // Gross Income
                double grossIncome = basicIncome + totalHonorarium + totalOtherIncome;
                txtGrossIncome.Text = grossIncome.ToString("N2");

                // Deductions
                double sss = double.Parse(txtSSS.Text);
                double philHealth = double.Parse(txtPhilHealth.Text);
                double pagibig = double.Parse(txtPagibig.Text);
                double tax = double.Parse(txtTax.Text);
                double regularDeductions = sss + philHealth + pagibig + tax;

                double sssLoan = double.Parse(txtSSSLoan.Text);
                double pagibigLoan = double.Parse(txtPagibigLoan.Text);
                double facultySavings = double.Parse(txtFacultySaving.Text);
                double salaryLoan = double.Parse(txtSalaryLoan.Text);
                double otherDeductionAmount = double.Parse(txtOtherDeductionAmount.Text);

                double totalOtherDeductions = sssLoan + pagibigLoan + facultySavings + salaryLoan + otherDeductionAmount;
                double totalDeductions = regularDeductions + totalOtherDeductions;

                txtTotalDeductions.Text = totalDeductions.ToString("N2");
                double netPay = grossIncome - totalDeductions;

            }
            catch (FormatException)
            {
           
                MessageBox.Show("pakisugurado lahat ng lalagyan my numeroos. Use '0' for empty values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }





        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtRatePerHour.Clear();
            txtHoursCutoff.Clear();
            txtIncomePerCutoff.Clear();
            txtHonRate.Clear();
            txtHonHours.Clear();
            txtTotalHonorarium.Clear();
            txtOtherRate.Clear();
            txtOtherHours.Clear();
            txtTotalOtherIncome.Clear();
            txtSSS.Clear();
            txtPhilHealth.Clear();
            txtPagibig.Clear();
            txtTax.Clear();
            txtSSSLoan.Clear();
            txtPagibigLoan.Clear();
            txtFacultySaving.Clear();
            txtSalaryLoan.Clear();
            txtOtherDeductionAmount.Clear();
            txtGrossIncome.Clear();
            txtTotalDeductions.Clear();
            emp_nuTxtbox.Clear();
            firstnameTxtbox.Clear();
            MNameTxtbox.Clear();
            surTxtbox.Clear();
            civil_statusTxtbox.Clear();
            desigTxtbox.Clear();
            txtRatePerHour.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";


            if (open.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(open.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
    }
}
