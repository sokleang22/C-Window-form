namespace else_if_statement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            if (txtScore.Text == "")
            {
                MessageBox.Show("Please, input Data in TextBox!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (float.Parse(txtScore.Text) >= 90)
            {
                lblResult.Text = "Grade : A";
            }
            else if (float.Parse(txtScore.Text) >= 80)
            {
                lblResult.Text = "Grade : B";
            }
            else if (float.Parse(txtScore.Text) >= 70)
            {
                lblResult.Text = "Grade : C";
            }
            else if (float.Parse(txtScore.Text) >= 60)
            {
                lblResult.Text = "Grade : D";
            }
            else if (float.Parse(txtScore.Text) >= 50)
            {
                lblResult.Text = "Grade : E";
            }
            else
            {
                lblResult.Text = "Grade : F";
            }
        }
    }
}
