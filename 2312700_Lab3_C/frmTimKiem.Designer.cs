namespace _2312700_Lab3_C
{
    partial class frmTimKiem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTimKiem));
            this.gbThongTin = new System.Windows.Forms.GroupBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.txtThongTin = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbTuyChon = new System.Windows.Forms.GroupBox();
            this.rdMSSV = new System.Windows.Forms.RadioButton();
            this.rbLop = new System.Windows.Forms.RadioButton();
            this.rbTen = new System.Windows.Forms.RadioButton();
            this.gbThongTin.SuspendLayout();
            this.gbTuyChon.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbThongTin
            // 
            this.gbThongTin.BackColor = System.Drawing.Color.LightBlue;
            this.gbThongTin.Controls.Add(this.btnTim);
            this.gbThongTin.Controls.Add(this.txtThongTin);
            this.gbThongTin.Controls.Add(this.label1);
            this.gbThongTin.Location = new System.Drawing.Point(66, 200);
            this.gbThongTin.Name = "gbThongTin";
            this.gbThongTin.Size = new System.Drawing.Size(694, 85);
            this.gbThongTin.TabIndex = 6;
            this.gbThongTin.TabStop = false;
            // 
            // btnTim
            // 
            this.btnTim.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.Location = new System.Drawing.Point(586, 21);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(91, 44);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // txtThongTin
            // 
            this.txtThongTin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThongTin.Location = new System.Drawing.Point(197, 29);
            this.txtThongTin.Name = "txtThongTin";
            this.txtThongTin.Size = new System.Drawing.Size(370, 30);
            this.txtThongTin.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightBlue;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(6, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhập Thông tin";
            // 
            // gbTuyChon
            // 
            this.gbTuyChon.BackColor = System.Drawing.Color.SteelBlue;
            this.gbTuyChon.Controls.Add(this.rdMSSV);
            this.gbTuyChon.Controls.Add(this.rbLop);
            this.gbTuyChon.Controls.Add(this.rbTen);
            this.gbTuyChon.Location = new System.Drawing.Point(66, 42);
            this.gbTuyChon.Name = "gbTuyChon";
            this.gbTuyChon.Size = new System.Drawing.Size(694, 100);
            this.gbTuyChon.TabIndex = 5;
            this.gbTuyChon.TabStop = false;
            // 
            // rdMSSV
            // 
            this.rdMSSV.AutoSize = true;
            this.rdMSSV.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdMSSV.ForeColor = System.Drawing.Color.LightBlue;
            this.rdMSSV.Location = new System.Drawing.Point(489, 38);
            this.rdMSSV.Name = "rdMSSV";
            this.rdMSSV.Size = new System.Drawing.Size(113, 36);
            this.rdMSSV.TabIndex = 1;
            this.rdMSSV.TabStop = true;
            this.rdMSSV.Text = "MSSV";
            this.rdMSSV.UseVisualStyleBackColor = true;
            // 
            // rbLop
            // 
            this.rbLop.AutoSize = true;
            this.rbLop.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLop.ForeColor = System.Drawing.Color.LightBlue;
            this.rbLop.Location = new System.Drawing.Point(282, 38);
            this.rbLop.Name = "rbLop";
            this.rbLop.Size = new System.Drawing.Size(86, 36);
            this.rbLop.TabIndex = 1;
            this.rbLop.TabStop = true;
            this.rbLop.Text = "Lớp";
            this.rbLop.UseVisualStyleBackColor = true;
            // 
            // rbTen
            // 
            this.rbTen.AutoSize = true;
            this.rbTen.BackColor = System.Drawing.Color.SteelBlue;
            this.rbTen.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTen.ForeColor = System.Drawing.Color.LightBlue;
            this.rbTen.Location = new System.Drawing.Point(64, 38);
            this.rbTen.Name = "rbTen";
            this.rbTen.Size = new System.Drawing.Size(81, 36);
            this.rbTen.TabIndex = 0;
            this.rbTen.TabStop = true;
            this.rbTen.Text = "Tên";
            this.rbTen.UseVisualStyleBackColor = false;
            // 
            // frmTimKiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(842, 378);
            this.Controls.Add(this.gbThongTin);
            this.Controls.Add(this.gbTuyChon);
            this.Name = "frmTimKiem";
            this.Text = "frmTimKiem";
            this.gbThongTin.ResumeLayout(false);
            this.gbThongTin.PerformLayout();
            this.gbTuyChon.ResumeLayout(false);
            this.gbTuyChon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox gbThongTin;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TextBox txtThongTin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbTuyChon;
        private System.Windows.Forms.RadioButton rdMSSV;
        private System.Windows.Forms.RadioButton rbLop;
        private System.Windows.Forms.RadioButton rbTen;
    }
}