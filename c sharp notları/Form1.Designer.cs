namespace c_sharp_notları
{
    partial class Form1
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
            this.btnGiriş = new System.Windows.Forms.Button();
            this.kullanıcıAdı = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Şifre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Yazı = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGiriş
            // 
            this.btnGiriş.Location = new System.Drawing.Point(82, 145);
            this.btnGiriş.Name = "btnGiriş";
            this.btnGiriş.Size = new System.Drawing.Size(92, 34);
            this.btnGiriş.TabIndex = 0;
            this.btnGiriş.Text = "Giriş Yap";
            this.btnGiriş.UseVisualStyleBackColor = true;
            this.btnGiriş.Click += new System.EventHandler(this.btnGiriş_Click);
            // 
            // kullanıcıAdı
            // 
            this.kullanıcıAdı.Location = new System.Drawing.Point(85, 21);
            this.kullanıcıAdı.Name = "kullanıcıAdı";
            this.kullanıcıAdı.Size = new System.Drawing.Size(100, 20);
            this.kullanıcıAdı.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Kullanıcı Adı:";
            // 
            // Şifre
            // 
            this.Şifre.Location = new System.Drawing.Point(82, 78);
            this.Şifre.Name = "Şifre";
            this.Şifre.Size = new System.Drawing.Size(100, 20);
            this.Şifre.TabIndex = 3;
            this.Şifre.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Şifre:";
            // 
            // Yazı
            // 
            this.Yazı.AutoSize = true;
            this.Yazı.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Yazı.Location = new System.Drawing.Point(12, 230);
            this.Yazı.Name = "Yazı";
            this.Yazı.Size = new System.Drawing.Size(0, 25);
            this.Yazı.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(240, 307);
            this.Controls.Add(this.Yazı);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Şifre);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.kullanıcıAdı);
            this.Controls.Add(this.btnGiriş);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGiriş;
        private System.Windows.Forms.TextBox kullanıcıAdı;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Şifre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label Yazı;
    }
}

