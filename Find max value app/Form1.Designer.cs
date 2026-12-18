namespace Find_max_value_app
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
            label1 = new Label();
            txtFirstNumber = new TextBox();
            txtSecondNumber = new TextBox();
            btnFindMax = new Button();
            btnReset = new Button();
            btnExit = new Button();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(216, 41);
            label1.Name = "label1";
            label1.Size = new Size(138, 20);
            label1.TabIndex = 0;
            label1.Text = "Find max value app";
            // 
            // txtFirstNumber
            // 
            txtFirstNumber.Location = new Point(99, 167);
            txtFirstNumber.Name = "txtFirstNumber";
            txtFirstNumber.Size = new Size(387, 27);
            txtFirstNumber.TabIndex = 1;
            // 
            // txtSecondNumber
            // 
            txtSecondNumber.Location = new Point(99, 282);
            txtSecondNumber.Name = "txtSecondNumber";
            txtSecondNumber.Size = new Size(387, 27);
            txtSecondNumber.TabIndex = 2;
            // 
            // btnFindMax
            // 
            btnFindMax.Location = new Point(99, 341);
            btnFindMax.Name = "btnFindMax";
            btnFindMax.Size = new Size(86, 39);
            btnFindMax.TabIndex = 3;
            btnFindMax.Text = "FIndMax";
            btnFindMax.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(250, 341);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(86, 38);
            btnReset.TabIndex = 4;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(400, 339);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(86, 40);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(103, 232);
            label2.Name = "label2";
            label2.Size = new Size(116, 20);
            label2.TabIndex = 6;
            label2.Text = "Second Number";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(103, 118);
            label3.Name = "label3";
            label3.Size = new Size(94, 20);
            label3.TabIndex = 7;
            label3.Text = "First Number";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(599, 535);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnFindMax);
            Controls.Add(txtSecondNumber);
            Controls.Add(txtFirstNumber);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtFirstNumber;
        private TextBox txtSecondNumber;
        private Button btnFindMax;
        private Button btnReset;
        private Button btnExit;
        private Label label2;
        private Label label3;
    }
}
