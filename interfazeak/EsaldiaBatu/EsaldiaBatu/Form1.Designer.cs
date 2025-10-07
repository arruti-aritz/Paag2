namespace EsaldiaBatu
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
            txtHitza = new TextBox();
            btnHitz1 = new Button();
            btnHitz2 = new Button();
            btnHitz3 = new Button();
            btnHitz4 = new Button();
            btnHitz5 = new Button();
            btnHitz6 = new Button();
            btnLotu = new Button();
            btnEzabatu = new Button();
            SuspendLayout();
            // 
            // txtHitza
            // 
            txtHitza.Location = new Point(254, 94);
            txtHitza.Name = "txtHitza";
            txtHitza.Size = new Size(264, 27);
            txtHitza.TabIndex = 0;
            // 
            // btnHitz1
            // 
            btnHitz1.Location = new Point(124, 186);
            btnHitz1.Name = "btnHitz1";
            btnHitz1.Size = new Size(94, 29);
            btnHitz1.TabIndex = 1;
            btnHitz1.Text = "Hitz 1";
            btnHitz1.UseVisualStyleBackColor = true;
            btnHitz1.Click += btnHitz1_Click;
            // 
            // btnHitz2
            // 
            btnHitz2.Enabled = false;
            btnHitz2.Location = new Point(339, 186);
            btnHitz2.Name = "btnHitz2";
            btnHitz2.Size = new Size(94, 29);
            btnHitz2.TabIndex = 2;
            btnHitz2.Text = "Hitz 2";
            btnHitz2.UseVisualStyleBackColor = true;
            btnHitz2.Click += btnHitz2_Click;
            // 
            // btnHitz3
            // 
            btnHitz3.Enabled = false;
            btnHitz3.Location = new Point(552, 186);
            btnHitz3.Name = "btnHitz3";
            btnHitz3.Size = new Size(94, 29);
            btnHitz3.TabIndex = 3;
            btnHitz3.Text = "Hitz 3";
            btnHitz3.UseVisualStyleBackColor = true;
            btnHitz3.Click += btnHitz3_Click;
            // 
            // btnHitz4
            // 
            btnHitz4.Enabled = false;
            btnHitz4.Location = new Point(124, 315);
            btnHitz4.Name = "btnHitz4";
            btnHitz4.Size = new Size(94, 29);
            btnHitz4.TabIndex = 4;
            btnHitz4.Text = "Hitz 4";
            btnHitz4.UseVisualStyleBackColor = true;
            btnHitz4.Click += btnHitz4_Click;
            // 
            // btnHitz5
            // 
            btnHitz5.Enabled = false;
            btnHitz5.Location = new Point(339, 315);
            btnHitz5.Name = "btnHitz5";
            btnHitz5.Size = new Size(94, 29);
            btnHitz5.TabIndex = 5;
            btnHitz5.Text = "Hitz 5";
            btnHitz5.UseVisualStyleBackColor = true;
            btnHitz5.Click += btnHitz5_Click;
            // 
            // btnHitz6
            // 
            btnHitz6.Enabled = false;
            btnHitz6.Location = new Point(552, 315);
            btnHitz6.Name = "btnHitz6";
            btnHitz6.Size = new Size(94, 29);
            btnHitz6.TabIndex = 6;
            btnHitz6.Text = "Hitz 6";
            btnHitz6.UseVisualStyleBackColor = true;
            btnHitz6.Click += btnHitz6_Click;
            // 
            // btnLotu
            // 
            btnLotu.Enabled = false;
            btnLotu.Location = new Point(254, 389);
            btnLotu.Name = "btnLotu";
            btnLotu.Size = new Size(94, 29);
            btnLotu.TabIndex = 7;
            btnLotu.Text = "Lotu";
            btnLotu.UseVisualStyleBackColor = true;
            btnLotu.Click += btnLotu_Click;
            // 
            // btnEzabatu
            // 
            btnEzabatu.Location = new Point(424, 389);
            btnEzabatu.Name = "btnEzabatu";
            btnEzabatu.Size = new Size(94, 29);
            btnEzabatu.TabIndex = 8;
            btnEzabatu.Text = "Ezabatu";
            btnEzabatu.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEzabatu);
            Controls.Add(btnLotu);
            Controls.Add(btnHitz6);
            Controls.Add(btnHitz5);
            Controls.Add(btnHitz4);
            Controls.Add(btnHitz3);
            Controls.Add(btnHitz2);
            Controls.Add(btnHitz1);
            Controls.Add(txtHitza);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtHitza;
        private Button btnHitz1;
        private Button btnHitz2;
        private Button btnHitz3;
        private Button btnHitz4;
        private Button btnHitz5;
        private Button btnHitz6;
        private Button btnLotu;
        private Button btnEzabatu;
    }
}
