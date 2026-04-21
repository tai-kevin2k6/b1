namespace b1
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
            this.labela = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.a = new System.Windows.Forms.TextBox();
            this.b = new System.Windows.Forms.TextBox();
            this.tong = new System.Windows.Forms.Label();
            this.hieu = new System.Windows.Forms.Label();
            this.tich = new System.Windows.Forms.Label();
            this.thuong = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.loi = new System.Windows.Forms.Label();
            this.thoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labela
            // 
            this.labela.AutoSize = true;
            this.labela.Location = new System.Drawing.Point(50, 41);
            this.labela.Name = "labela";
            this.labela.Size = new System.Drawing.Size(42, 16);
            this.labela.TabIndex = 0;
            this.labela.Text = "Số A :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(50, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Số B :";
            // 
            // a
            // 
            this.a.Location = new System.Drawing.Point(149, 41);
            this.a.Name = "a";
            this.a.Size = new System.Drawing.Size(449, 22);
            this.a.TabIndex = 2;
            // 
            // b
            // 
            this.b.Location = new System.Drawing.Point(149, 83);
            this.b.Name = "b";
            this.b.Size = new System.Drawing.Size(449, 22);
            this.b.TabIndex = 3;
            // 
            // tong
            // 
            this.tong.AutoSize = true;
            this.tong.Location = new System.Drawing.Point(50, 166);
            this.tong.Name = "tong";
            this.tong.Size = new System.Drawing.Size(83, 16);
            this.tong.TabIndex = 5;
            this.tong.Text = "Tổng A + B =";
            // 
            // hieu
            // 
            this.hieu.AutoSize = true;
            this.hieu.Location = new System.Drawing.Point(50, 209);
            this.hieu.Name = "hieu";
            this.hieu.Size = new System.Drawing.Size(76, 16);
            this.hieu.TabIndex = 6;
            this.hieu.Text = "Hiệu A - B =";
            // 
            // tich
            // 
            this.tich.AutoSize = true;
            this.tich.Location = new System.Drawing.Point(50, 250);
            this.tich.Name = "tich";
            this.tich.Size = new System.Drawing.Size(76, 16);
            this.tich.TabIndex = 7;
            this.tich.Text = "Tích A x B =";
            // 
            // thuong
            // 
            this.thuong.AutoSize = true;
            this.thuong.Location = new System.Drawing.Point(50, 289);
            this.thuong.Name = "thuong";
            this.thuong.Size = new System.Drawing.Size(94, 16);
            this.thuong.TabIndex = 8;
            this.thuong.Text = "Thương A / B =";
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(641, 40);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(121, 65);
            this.btnSubmit.TabIndex = 4;
            this.btnSubmit.Text = "Tính";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_click);
            // 
            // loi
            // 
            this.loi.AutoSize = true;
            this.loi.Location = new System.Drawing.Point(146, 121);
            this.loi.Name = "loi";
            this.loi.Size = new System.Drawing.Size(0, 16);
            this.loi.TabIndex = 9;
            this.loi.Click += new System.EventHandler(this.label1_Click_2);
            // 
            // thoat
            // 
            this.thoat.Location = new System.Drawing.Point(641, 352);
            this.thoat.Name = "thoat";
            this.thoat.Size = new System.Drawing.Size(121, 63);
            this.thoat.TabIndex = 10;
            this.thoat.Text = "Thoát";
            this.thoat.UseVisualStyleBackColor = true;
            this.thoat.Click += new System.EventHandler(this.thoat_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.thoat);
            this.Controls.Add(this.loi);
            this.Controls.Add(this.thuong);
            this.Controls.Add(this.tich);
            this.Controls.Add(this.hieu);
            this.Controls.Add(this.tong);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.b);
            this.Controls.Add(this.a);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labela);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labela;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox a;
        private System.Windows.Forms.TextBox b;
        private System.Windows.Forms.Label tong;
        private System.Windows.Forms.Label hieu;
        private System.Windows.Forms.Label tich;
        private System.Windows.Forms.Label thuong;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label loi;
        private System.Windows.Forms.Button thoat;
    }
}

