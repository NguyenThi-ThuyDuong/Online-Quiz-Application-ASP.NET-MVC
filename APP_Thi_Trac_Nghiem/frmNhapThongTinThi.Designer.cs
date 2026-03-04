namespace APP_Thi_Trac_Nghiem
{
    partial class frmNhapThongTinThi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboLichThi = new System.Windows.Forms.ComboBox();
            this.btnBatDau = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.txtMaLich = new System.Windows.Forms.TextBox();
            this.txtMaDe = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(170, 90);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(460, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "NHẬP THÔNG TIN THI";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblHoTen.Location = new System.Drawing.Point(170, 150);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(111, 25);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Thí sinh: ---";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label2.Location = new System.Drawing.Point(170, 200);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 28);
            this.label2.TabIndex = 2;
            this.label2.Text = "Chọn lịch thi:";
            // 
            // cboLichThi
            // 
            this.cboLichThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLichThi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboLichThi.FormattingEnabled = true;
            this.cboLichThi.Location = new System.Drawing.Point(350, 200);
            this.cboLichThi.Name = "cboLichThi";
            this.cboLichThi.Size = new System.Drawing.Size(280, 33);
            this.cboLichThi.TabIndex = 3;
            // 
            // btnBatDau
            // 
            this.btnBatDau.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnBatDau.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBatDau.ForeColor = System.Drawing.Color.White;
            this.btnBatDau.Location = new System.Drawing.Point(230, 300);
            this.btnBatDau.Name = "btnBatDau";
            this.btnBatDau.Size = new System.Drawing.Size(130, 50);
            this.btnBatDau.TabIndex = 4;
            this.btnBatDau.Text = "Bắt đầu";
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.IndianRed;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHuy.ForeColor = System.Drawing.Color.White;
            this.btnHuy.Location = new System.Drawing.Point(420, 300);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(130, 50);
            this.btnHuy.TabIndex = 5;
            this.btnHuy.Text = "Hủy";
            // 
            // txtMaLich
            // 
            this.txtMaLich.Location = new System.Drawing.Point(20, 20);
            this.txtMaLich.Name = "txtMaLich";
            this.txtMaLich.Size = new System.Drawing.Size(10, 22);
            this.txtMaLich.TabIndex = 6;
            this.txtMaLich.Visible = false;
            // 
            // txtMaDe
            // 
            this.txtMaDe.Location = new System.Drawing.Point(40, 20);
            this.txtMaDe.Name = "txtMaDe";
            this.txtMaDe.Size = new System.Drawing.Size(10, 22);
            this.txtMaDe.TabIndex = 7;
            this.txtMaDe.Visible = false;
            // 
            // frmNhapThongTinThi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(224, 255, 255);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtMaDe);
            this.Controls.Add(this.txtMaLich);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnBatDau);
            this.Controls.Add(this.cboLichThi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmNhapThongTinThi";
            this.Text = "frmNhapThongTinThi";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboLichThi;
        private System.Windows.Forms.Button btnBatDau;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.TextBox txtMaLich;
        private System.Windows.Forms.TextBox txtMaDe;
    }
}
