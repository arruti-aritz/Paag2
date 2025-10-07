namespace kaixoMundua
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
            btnKaixoMundua = new Button();
            btnItxi = new Button();
            SuspendLayout();
            // 
            // btnKaixoMundua
            // 
            btnKaixoMundua.Font = new Font("MV Boli", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKaixoMundua.Location = new Point(152, 150);
            btnKaixoMundua.Name = "btnKaixoMundua";
            btnKaixoMundua.Size = new Size(221, 103);
            btnKaixoMundua.TabIndex = 0;
            btnKaixoMundua.Text = "Kaixo Mundua";
            btnKaixoMundua.UseVisualStyleBackColor = true;
            btnKaixoMundua.Click += btnKaixoMundua_Click;
            // 
            // btnItxi
            // 
            btnItxi.Font = new Font("MV Boli", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnItxi.Location = new Point(483, 150);
            btnItxi.Name = "btnItxi";
            btnItxi.Size = new Size(221, 103);
            btnItxi.TabIndex = 1;
            btnItxi.Text = "Itxi";
            btnItxi.UseVisualStyleBackColor = true;
            btnItxi.Click += btnItxi_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnItxi);
            Controls.Add(btnKaixoMundua);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnKaixoMundua;
        private Button btnItxi;
    }
}
