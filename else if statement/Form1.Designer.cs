namespace else_if_statement
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtScore = new TextBox();
            lblResult = new Label();
            btnResult = new Button();
            SuspendLayout();
            // 
            // txtScore
            // 
            txtScore.Font = new Font("Segoe UI", 14F);
            txtScore.Location = new Point(229, 168);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(291, 39);
            txtScore.TabIndex = 0;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 12F);
            lblResult.Location = new Point(328, 113);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(74, 28);
            lblResult.TabIndex = 1;
            lblResult.Text = "Grade :";
            // 
            // btnResult
            // 
            btnResult.BackColor = Color.BurlyWood;
            btnResult.ForeColor = SystemColors.ControlText;
            btnResult.Location = new Point(305, 246);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(115, 41);
            btnResult.TabIndex = 2;
            btnResult.Text = "Click Result";
            btnResult.UseVisualStyleBackColor = false;
            btnResult.Click += btnResult_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnResult);
            Controls.Add(lblResult);
            Controls.Add(txtScore);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtScore;
        private Label lblResult;
        private Button btnResult;
    }
}
