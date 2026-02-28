namespace Proje_Hastane
{
    partial class frm_doktorGiris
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
            this.maskedTextBox2 = new System.Windows.Forms.MaskedTextBox();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.Tc = new System.Windows.Forms.Label();
            this.Şifre = new System.Windows.Forms.Label();
            this.BTNGRSYP = new System.Windows.Forms.Button();
            this.lnkuyeol = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // maskedTextBox2
            // 
            this.maskedTextBox2.Location = new System.Drawing.Point(126, 84);
            this.maskedTextBox2.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.maskedTextBox2.Mask = "00000000000";
            this.maskedTextBox2.Name = "maskedTextBox2";
            this.maskedTextBox2.Size = new System.Drawing.Size(172, 31);
            this.maskedTextBox2.TabIndex = 15;
            this.maskedTextBox2.ValidatingType = typeof(int);
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Location = new System.Drawing.Point(126, 125);
            this.maskedTextBox1.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(175, 31);
            this.maskedTextBox1.TabIndex = 14;
            // 
            // Tc
            // 
            this.Tc.AutoSize = true;
            this.Tc.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Tc.Location = new System.Drawing.Point(14, 84);
            this.Tc.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Tc.Name = "Tc";
            this.Tc.Size = new System.Drawing.Size(102, 23);
            this.Tc.TabIndex = 10;
            this.Tc.Text = "TC Kimlik No:";
            this.Tc.Click += new System.EventHandler(this.Tc_Click);
            // 
            // Şifre
            // 
            this.Şifre.AutoSize = true;
            this.Şifre.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Şifre.Location = new System.Drawing.Point(72, 133);
            this.Şifre.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Şifre.Name = "Şifre";
            this.Şifre.Size = new System.Drawing.Size(44, 23);
            this.Şifre.TabIndex = 13;
            this.Şifre.Text = "Şifre:";
            // 
            // BTNGRSYP
            // 
            this.BTNGRSYP.Location = new System.Drawing.Point(188, 166);
            this.BTNGRSYP.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BTNGRSYP.Name = "BTNGRSYP";
            this.BTNGRSYP.Size = new System.Drawing.Size(113, 33);
            this.BTNGRSYP.TabIndex = 12;
            this.BTNGRSYP.Text = "Giriş Yap";
            this.BTNGRSYP.UseVisualStyleBackColor = true;
            // 
            // lnkuyeol
            // 
            this.lnkuyeol.AutoSize = true;
            this.lnkuyeol.Location = new System.Drawing.Point(311, 171);
            this.lnkuyeol.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lnkuyeol.Name = "lnkuyeol";
            this.lnkuyeol.Size = new System.Drawing.Size(62, 23);
            this.lnkuyeol.TabIndex = 11;
            this.lnkuyeol.TabStop = true;
            this.lnkuyeol.Text = "Üye Ol";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe Script", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(26, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(358, 53);
            this.label1.TabIndex = 9;
            this.label1.Text = "Doktor Giriş Paneli";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // frm_doktorGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSeaGreen;
            this.ClientSize = new System.Drawing.Size(418, 220);
            this.Controls.Add(this.maskedTextBox2);
            this.Controls.Add(this.maskedTextBox1);
            this.Controls.Add(this.Tc);
            this.Controls.Add(this.Şifre);
            this.Controls.Add(this.BTNGRSYP);
            this.Controls.Add(this.lnkuyeol);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Corbel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "frm_doktorGiris";
            this.Text = "frm_doktorGiris";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MaskedTextBox maskedTextBox2;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.Label Tc;
        private System.Windows.Forms.Label Şifre;
        private System.Windows.Forms.Button BTNGRSYP;
        private System.Windows.Forms.LinkLabel lnkuyeol;
        private System.Windows.Forms.Label label1;
    }
}