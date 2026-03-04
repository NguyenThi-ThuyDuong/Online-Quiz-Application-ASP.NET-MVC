namespace APP_Thi_Trac_Nghiem
{
    partial class frmDanhSachLichThiSV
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.dgvLichThi = new System.Windows.Forms.DataGridView();
            this.ColMaLichThi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTenDe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMonHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNgayThi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColGioBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDiaDiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.btnThoat = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichThi)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ============================
            // FORM STYLE
            // ============================

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.ClientSize = new System.Drawing.Size(1400, 750);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmDanhSachLichThiSV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Xem lịch thi";

            // ============================
            // HEADER PANEL
            // ============================

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1400, 120);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // ============================
            // TITLE LABEL
            // ============================

            this.lblTitle.Text = "DANH SÁCH LỊCH THI";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;

            // ============================
            // CONTENT PANEL
            // ============================

            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.pnlContent.Location = new System.Drawing.Point(0, 120);
            this.pnlContent.Size = new System.Drawing.Size(1400, 570);
            this.pnlContent.Padding = new System.Windows.Forms.Padding(30);

            // ============================
            // LABEL CHON MON HOC
            // ============================

            this.label1.Text = "Chọn môn học:";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Size = new System.Drawing.Size(130, 28);
            this.label1.AutoSize = false;

            // ============================
            // COMBOBOX MON HOC
            // ============================

            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboMonHoc.FormattingEnabled = true;
            this.cboMonHoc.Location = new System.Drawing.Point(165, 18);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(350, 33);

            // ============================
            // DATAGRIDVIEW
            // ============================

            this.dgvLichThi.AllowUserToAddRows = false;
            this.dgvLichThi.AllowUserToDeleteRows = false;
            this.dgvLichThi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichThi.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichThi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLichThi.ColumnHeadersHeight = 45;
            this.dgvLichThi.EnableHeadersVisualStyles = false;
            this.dgvLichThi.GridColor = System.Drawing.Color.FromArgb(220, 230, 240);
            this.dgvLichThi.Location = new System.Drawing.Point(30, 70);
            this.dgvLichThi.Name = "dgvLichThi";
            this.dgvLichThi.ReadOnly = true;
            this.dgvLichThi.RowHeadersWidth = 51;
            this.dgvLichThi.RowTemplate.Height = 35;
            this.dgvLichThi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichThi.Size = new System.Drawing.Size(1340, 470);
            this.dgvLichThi.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.dgvLichThi.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLichThi.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dgvLichThi.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvLichThi.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 250, 255);
            this.dgvLichThi.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.dgvLichThi.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            this.dgvLichThi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.ColMaLichThi,
                this.ColTenDe,
                this.ColMonHoc,
                this.ColNgayThi,
                this.ColGioBatDau,
                this.ColDiaDiem,
                this.ColGhiChu
            });

            // ============================
            // DATAGRIDVIEW COLUMNS
            // ============================

            this.ColMaLichThi.DataPropertyName = "MaLichThi";
            this.ColMaLichThi.HeaderText = "Mã";
            this.ColMaLichThi.MinimumWidth = 6;
            this.ColMaLichThi.Name = "ColMaLichThi";
            this.ColMaLichThi.ReadOnly = true;

            this.ColTenDe.DataPropertyName = "TenDe";
            this.ColTenDe.HeaderText = "Tên đề thi";
            this.ColTenDe.MinimumWidth = 6;
            this.ColTenDe.Name = "ColTenDe";
            this.ColTenDe.ReadOnly = true;

            this.ColMonHoc.DataPropertyName = "TenMH";
            this.ColMonHoc.HeaderText = "Môn học";
            this.ColMonHoc.MinimumWidth = 6;
            this.ColMonHoc.Name = "ColMonHoc";
            this.ColMonHoc.ReadOnly = true;

            this.ColNgayThi.DataPropertyName = "NgayThi";
            this.ColNgayThi.HeaderText = "Ngày thi";
            this.ColNgayThi.MinimumWidth = 6;
            this.ColNgayThi.Name = "ColNgayThi";
            this.ColNgayThi.ReadOnly = true;

            this.ColGioBatDau.DataPropertyName = "GioBatDau";
            this.ColGioBatDau.HeaderText = "Giờ bắt đầu";
            this.ColGioBatDau.MinimumWidth = 6;
            this.ColGioBatDau.Name = "ColGioBatDau";
            this.ColGioBatDau.ReadOnly = true;

            this.ColDiaDiem.DataPropertyName = "DiaDiem";
            this.ColDiaDiem.HeaderText = "Địa điểm";
            this.ColDiaDiem.MinimumWidth = 6;
            this.ColDiaDiem.Name = "ColDiaDiem";
            this.ColDiaDiem.ReadOnly = true;

            this.ColGhiChu.DataPropertyName = "GhiChu";
            this.ColGhiChu.HeaderText = "Ghi chú";
            this.ColGhiChu.MinimumWidth = 6;
            this.ColGhiChu.Name = "ColGhiChu";
            this.ColGhiChu.ReadOnly = true;

            // ============================
            // FOOTER PANEL
            // ============================

            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.pnlFooter.Location = new System.Drawing.Point(0, 690);
            this.pnlFooter.Size = new System.Drawing.Size(1400, 60);
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(30, 10, 30, 10);
            this.pnlFooter.Controls.Add(this.lblSoLuong);
            this.pnlFooter.Controls.Add(this.btnThoat);

            // ============================
            // LABEL SO LUONG
            // ============================

            this.lblSoLuong.Text = "Số lịch thi: 0";
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSoLuong.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblSoLuong.Location = new System.Drawing.Point(30, 18);
            this.lblSoLuong.Size = new System.Drawing.Size(200, 25);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.AutoSize = true;

            // ============================
            // BUTTON THOAT
            // ============================

            this.btnThoat.Text = "Thoát";
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnThoat.Location = new System.Drawing.Point(1220, 10);
            this.btnThoat.Size = new System.Drawing.Size(150, 40);
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.FlatAppearance.BorderSize = 0;
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThoat.Name = "btnThoat";

            // ============================
            // ADD CONTROLS TO CONTENT PANEL
            // ============================

            this.pnlContent.Controls.Add(this.label1);
            this.pnlContent.Controls.Add(this.cboMonHoc);
            this.pnlContent.Controls.Add(this.dgvLichThi);

            // ============================
            // ADD PANELS TO FORM
            // ============================

            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);

            this.pnlHeader.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichThi)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.DataGridView dgvLichThi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMaLichThi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTenDe;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMonHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNgayThi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColGioBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDiaDiem;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColGhiChu;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Button btnThoat;
    }
}