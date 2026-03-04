namespace APP_Thi_Trac_Nghiem
{
    partial class frmLichSuThi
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
            this.dgvLichSuThi = new System.Windows.Forms.DataGridView();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.btnLoc = new System.Windows.Forms.Button();
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.lblMonHoc = new System.Windows.Forms.Label();
            this.btnXemChiTiet = new System.Windows.Forms.Button();
            this.btnThongTinSV = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuThi)).BeginInit();
            this.SuspendLayout();

            // ============================
            // FORM STYLE
            // ============================

            this.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmLichSuThi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lịch Sử Thi";

            // ============================
            // HEADER PANEL
            // ============================

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1000, 120);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // ============================
            // TITLE LABEL
            // ============================

            this.lblTitle.Text = "LỊCH SỬ THI";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;

            // ============================
            // CONTENT PANEL
            // ============================

            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.pnlContent.Location = new System.Drawing.Point(0, 120);
            this.pnlContent.Size = new System.Drawing.Size(1000, 530);
            this.pnlContent.Padding = new System.Windows.Forms.Padding(30);

            // ============================
            // LABEL MON HOC
            // ============================

            this.lblMonHoc.Text = "Môn học:";
            this.lblMonHoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMonHoc.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblMonHoc.Location = new System.Drawing.Point(30, 20);
            this.lblMonHoc.Size = new System.Drawing.Size(100, 25);
            this.lblMonHoc.AutoSize = false;

            // ============================
            // COMBOBOX MON HOC
            // ============================

            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboMonHoc.Location = new System.Drawing.Point(130, 18);
            this.cboMonHoc.Size = new System.Drawing.Size(280, 28);
            this.cboMonHoc.Name = "cboMonHoc";

            // ============================
            // BUTTON LOC
            // ============================

            this.btnLoc.Text = "Lọc";
            this.btnLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoc.Location = new System.Drawing.Point(430, 16);
            this.btnLoc.Size = new System.Drawing.Size(100, 35);
            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.FlatAppearance.BorderSize = 0;
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.Name = "btnLoc";

            // ============================
            // DATAGRIDVIEW
            // ============================

            this.dgvLichSuThi.AllowUserToAddRows = false;
            this.dgvLichSuThi.AllowUserToDeleteRows = false;
            this.dgvLichSuThi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichSuThi.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichSuThi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLichSuThi.ColumnHeadersHeight = 45;
            this.dgvLichSuThi.EnableHeadersVisualStyles = false;
            this.dgvLichSuThi.GridColor = System.Drawing.Color.FromArgb(220, 230, 240);
            this.dgvLichSuThi.Location = new System.Drawing.Point(30, 70);
            this.dgvLichSuThi.Name = "dgvLichSuThi";
            this.dgvLichSuThi.ReadOnly = true;
            this.dgvLichSuThi.RowHeadersWidth = 51;
            this.dgvLichSuThi.RowTemplate.Height = 35;
            this.dgvLichSuThi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichSuThi.Size = new System.Drawing.Size(940, 370);
            this.dgvLichSuThi.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.dgvLichSuThi.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLichSuThi.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dgvLichSuThi.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvLichSuThi.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 250, 255);
            this.dgvLichSuThi.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.dgvLichSuThi.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            // ============================
            // BUTTON XEM CHI TIET
            // ============================

            this.btnXemChiTiet.Text = "Xem chi tiết";
            this.btnXemChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemChiTiet.Location = new System.Drawing.Point(30, 460);
            this.btnXemChiTiet.Size = new System.Drawing.Size(130, 40);
            this.btnXemChiTiet.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this.btnXemChiTiet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemChiTiet.FlatAppearance.BorderSize = 0;
            this.btnXemChiTiet.ForeColor = System.Drawing.Color.White;
            this.btnXemChiTiet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemChiTiet.Name = "btnXemChiTiet";

            // ============================
            // BUTTON THONG TIN SV
            // ============================

            this.btnThongTinSV.Text = "Thông tin SV";
            this.btnThongTinSV.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThongTinSV.Location = new System.Drawing.Point(710, 460);
            this.btnThongTinSV.Size = new System.Drawing.Size(130, 40);
            this.btnThongTinSV.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnThongTinSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongTinSV.FlatAppearance.BorderSize = 0;
            this.btnThongTinSV.ForeColor = System.Drawing.Color.White;
            this.btnThongTinSV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThongTinSV.Name = "btnThongTinSV";

            // ============================
            // BUTTON TRANG CHU
            // ============================

            this.btnTrangChu.Text = "Trang chủ";
            this.btnTrangChu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTrangChu.Location = new System.Drawing.Point(850, 460);
            this.btnTrangChu.Size = new System.Drawing.Size(120, 40);
            this.btnTrangChu.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnTrangChu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrangChu.FlatAppearance.BorderSize = 0;
            this.btnTrangChu.ForeColor = System.Drawing.Color.White;
            this.btnTrangChu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrangChu.Name = "btnTrangChu";

            // ============================
            // ADD CONTROLS TO CONTENT PANEL
            // ============================

            this.pnlContent.Controls.Add(this.lblMonHoc);
            this.pnlContent.Controls.Add(this.cboMonHoc);
            this.pnlContent.Controls.Add(this.btnLoc);
            this.pnlContent.Controls.Add(this.dgvLichSuThi);
            this.pnlContent.Controls.Add(this.btnXemChiTiet);
            this.pnlContent.Controls.Add(this.btnThongTinSV);
            this.pnlContent.Controls.Add(this.btnTrangChu);

            // ============================
            // ADD PANELS TO FORM
            // ============================

            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);

            this.pnlHeader.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuThi)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.DataGridView dgvLichSuThi;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Label lblMonHoc;
        private System.Windows.Forms.Button btnXemChiTiet;
        private System.Windows.Forms.Button btnThongTinSV;
    }
}