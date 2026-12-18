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
        public Form1()
        {
            InitializeComponent();
        }
        private void btnFindMax_Click(object sender, EventArgs e)
        {
            float num1, num2, max;
            if ((txtFirstNumber.Text == "") && (txtSecondNumber.Text == ""))
            {
                MessageBox.Show("Field is required!", "Alert", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                num1 = float.Parse(txtFirstNumber.Text);
                num2 = float.Parse(txtSecondNumber.Text);
                if (num1 > num2)
                {
                    max = num1;
                }
                else
                {
                    max = num2;
                }
                MessageBox.Show("តម្លៃធំជាងគេត្រូវបានរកឃើញគឺ៖" + max.ToString());
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtFirstNumber.Text = string.Empty;
            txtSecondNumber.Text = string.Empty;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
