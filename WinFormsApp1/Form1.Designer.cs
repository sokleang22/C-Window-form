namespace WinFormsApp1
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
            lblResult = new Label();
            txtScore = new TextBox();
            btnResult = new Button();
            SuspendLayout();
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(213, 133);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(89, 20);
            lblResult.TabIndex = 0;
            lblResult.Text = "Enter score :";
            // 
            // txtScore
            // 
            txtScore.Location = new Point(152, 175);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(230, 27);
            txtScore.TabIndex = 1;
            // 
            // btnResult
            // 
            btnResult.Location = new Point(213, 228);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(96, 36);
            btnResult.TabIndex = 2;
            btnResult.Text = "click result";
            btnResult.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(530, 439);
            Controls.Add(btnResult);
            Controls.Add(txtScore);
            Controls.Add(lblResult);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResult;
        private TextBox txtScore;
        private Button btnResult;
    }
}
