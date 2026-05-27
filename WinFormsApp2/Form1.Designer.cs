namespace WinFormsApp2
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
            btnFrom = new Button();
            btnTo = new Button();
            btnCopy = new Button();
            txtFrom = new TextBox();
            txtTo = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnFrom
            // 
            btnFrom.AccessibleDescription = "";
            btnFrom.Location = new Point(178, 53);
            btnFrom.Name = "btnFrom";
            btnFrom.Size = new Size(157, 23);
            btnFrom.TabIndex = 0;
            btnFrom.Text = "Задати, що копіювати";
            btnFrom.UseVisualStyleBackColor = true;
            // 
            // btnTo
            // 
            btnTo.Location = new Point(178, 105);
            btnTo.Name = "btnTo";
            btnTo.Size = new Size(157, 23);
            btnTo.TabIndex = 1;
            btnTo.Text = "Задати куди копіювати";
            btnTo.UseVisualStyleBackColor = true;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(178, 205);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(157, 23);
            btnCopy.TabIndex = 2;
            btnCopy.Text = "Копіювати";
            btnCopy.UseVisualStyleBackColor = true;
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(31, 53);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(130, 23);
            txtFrom.TabIndex = 3;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(31, 106);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(130, 23);
            txtTo.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(74, 25);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 5;
            label1.Text = "Шлях";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(357, 259);
            Controls.Add(label1);
            Controls.Add(txtTo);
            Controls.Add(txtFrom);
            Controls.Add(btnCopy);
            Controls.Add(btnTo);
            Controls.Add(btnFrom);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnFrom;
        private Button btnTo;
        private Button btnCopy;
        private TextBox txtFrom;
        private TextBox txtTo;
        private Label label1;
    }
}
