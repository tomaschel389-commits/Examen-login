namespace Examen_login
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.textnt1 = new System.Windows.Forms.TextBox();
            this.textnt2 = new System.Windows.Forms.TextBox();
            this.textnt3 = new System.Windows.Forms.TextBox();
            this.textnt4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(254, 41);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textnt1
            // 
            this.textnt1.Location = new System.Drawing.Point(466, 57);
            this.textnt1.Name = "textnt1";
            this.textnt1.Size = new System.Drawing.Size(100, 20);
            this.textnt1.TabIndex = 1;
            // 
            // textnt2
            // 
            this.textnt2.Location = new System.Drawing.Point(466, 132);
            this.textnt2.Name = "textnt2";
            this.textnt2.Size = new System.Drawing.Size(100, 20);
            this.textnt2.TabIndex = 3;
            // 
            // textnt3
            // 
            this.textnt3.Location = new System.Drawing.Point(466, 218);
            this.textnt3.Name = "textnt3";
            this.textnt3.Size = new System.Drawing.Size(100, 20);
            this.textnt3.TabIndex = 5;
            // 
            // textnt4
            // 
            this.textnt4.Location = new System.Drawing.Point(466, 275);
            this.textnt4.Name = "textnt4";
            this.textnt4.Size = new System.Drawing.Size(100, 20);
            this.textnt4.TabIndex = 6;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textnt4);
            this.Controls.Add(this.textnt3);
            this.Controls.Add(this.textnt2);
            this.Controls.Add(this.textnt1);
            this.Controls.Add(this.button1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textnt1;
        private System.Windows.Forms.TextBox textnt2;
        private System.Windows.Forms.TextBox textnt3;
        private System.Windows.Forms.TextBox textnt4;
    }
}