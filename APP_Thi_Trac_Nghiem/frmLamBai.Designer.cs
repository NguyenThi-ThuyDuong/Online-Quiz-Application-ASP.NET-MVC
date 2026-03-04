namespace APP_Thi_Trac_Nghiem
{
    partial class frmLamBai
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
            this.lblTenTS = new System.Windows.Forms.Label();
            this.lblMaMon = new System.Windows.Forms.Label();
            this.lblSoCauHoi = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblTG = new System.Windows.Forms.Label();
            this.pnlGridCauHoi = new System.Windows.Forms.Panel();
            this.pnlNavigation = new System.Windows.Forms.Panel();
            this.btnDau = new System.Windows.Forms.Button();
            this.btnTruoc = new System.Windows.Forms.Button();
            this.btnSau = new System.Windows.Forms.Button();
            this.btnCuoi = new System.Windows.Forms.Button();
            this.btnNopBai = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblSoCau = new System.Windows.Forms.Label();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.pnlAnswers = new System.Windows.Forms.Panel();
            this.rdoA = new System.Windows.Forms.RadioButton();
            this.rdoB = new System.Windows.Forms.RadioButton();
            this.rdoC = new System.Windows.Forms.RadioButton();
            this.rdoD = new System.Windows.Forms.RadioButton();
            this.pnlHeader.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlNavigation.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlAnswers.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblTenTS);
            this.pnlHeader.Controls.Add(this.lblMaMon);
            this.pnlHeader.Controls.Add(this.lblSoCauHoi);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.pnlHeader.Size = new System.Drawing.Size(1600, 140);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "LÀM BÀI THI";
            // 
            // lblTenTS
            // 
            this.lblTenTS.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTenTS.ForeColor = System.Drawing.Color.White;
            this.lblTenTS.Location = new System.Drawing.Point(30, 70);
            this.lblTenTS.Name = "lblTenTS";
            this.lblTenTS.Size = new System.Drawing.Size(100, 23);
            this.lblTenTS.TabIndex = 1;
            this.lblTenTS.Text = "Thí sinh:";
            // 
            // lblMaMon
            // 
            this.lblMaMon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMaMon.ForeColor = System.Drawing.Color.White;
            this.lblMaMon.Location = new System.Drawing.Point(450, 70);
            this.lblMaMon.Name = "lblMaMon";
            this.lblMaMon.Size = new System.Drawing.Size(100, 23);
            this.lblMaMon.TabIndex = 2;
            this.lblMaMon.Text = "Mã môn:";
            // 
            // lblSoCauHoi
            // 
            this.lblSoCauHoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoCauHoi.ForeColor = System.Drawing.Color.White;
            this.lblSoCauHoi.Location = new System.Drawing.Point(30, 100);
            this.lblSoCauHoi.Name = "lblSoCauHoi";
            this.lblSoCauHoi.Size = new System.Drawing.Size(100, 23);
            this.lblSoCauHoi.TabIndex = 3;
            this.lblSoCauHoi.Text = "Số câu hỏi:";
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.pnlLeft.Controls.Add(this.lblTimer);
            this.pnlLeft.Controls.Add(this.lblTG);
            this.pnlLeft.Controls.Add(this.pnlGridCauHoi);
            this.pnlLeft.Controls.Add(this.pnlNavigation);
            this.pnlLeft.Controls.Add(this.btnNopBai);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 140);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(30);
            this.pnlLeft.Size = new System.Drawing.Size(500, 760);
            this.pnlLeft.TabIndex = 1;
            // 
            // lblTimer
            // 
            this.lblTimer.Font = new System.Drawing.Font("Consolas", 18F, System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblTimer.Location = new System.Drawing.Point(150, 15);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(100, 23);
            this.lblTimer.TabIndex = 0;
            this.lblTimer.Text = "30:00";
            // 
            // lblTG
            // 
            this.lblTG.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblTG.Location = new System.Drawing.Point(30, 20);
            this.lblTG.Name = "lblTG";
            this.lblTG.Size = new System.Drawing.Size(100, 23);
            this.lblTG.TabIndex = 1;
            this.lblTG.Text = "Thời gian:";
            // 
            // pnlGridCauHoi
            // 
            this.pnlGridCauHoi.AutoScroll = true;
            this.pnlGridCauHoi.BackColor = System.Drawing.Color.White;
            this.pnlGridCauHoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGridCauHoi.Location = new System.Drawing.Point(30, 70);
            this.pnlGridCauHoi.Name = "pnlGridCauHoi";
            this.pnlGridCauHoi.Size = new System.Drawing.Size(440, 420);
            this.pnlGridCauHoi.TabIndex = 2;
            // 
            // pnlNavigation
            // 
            this.pnlNavigation.Controls.Add(this.btnDau);
            this.pnlNavigation.Controls.Add(this.btnTruoc);
            this.pnlNavigation.Controls.Add(this.btnSau);
            this.pnlNavigation.Controls.Add(this.btnCuoi);
            this.pnlNavigation.Location = new System.Drawing.Point(30, 500);
            this.pnlNavigation.Name = "pnlNavigation";
            this.pnlNavigation.Size = new System.Drawing.Size(440, 50);
            this.pnlNavigation.TabIndex = 3;
            // 
            // btnDau
            // 
            this.btnDau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnDau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDau.ForeColor = System.Drawing.Color.White;
            this.btnDau.Location = new System.Drawing.Point(0, 0);
            this.btnDau.Name = "btnDau";
            this.btnDau.Size = new System.Drawing.Size(100, 45);
            this.btnDau.TabIndex = 0;
            this.btnDau.Text = "|<";
            this.btnDau.UseVisualStyleBackColor = false;
            // 
            // btnTruoc
            // 
            this.btnTruoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnTruoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTruoc.ForeColor = System.Drawing.Color.White;
            this.btnTruoc.Location = new System.Drawing.Point(110, 0);
            this.btnTruoc.Name = "btnTruoc";
            this.btnTruoc.Size = new System.Drawing.Size(100, 45);
            this.btnTruoc.TabIndex = 1;
            this.btnTruoc.Text = "<";
            this.btnTruoc.UseVisualStyleBackColor = false;
            // 
            // btnSau
            // 
            this.btnSau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnSau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSau.ForeColor = System.Drawing.Color.White;
            this.btnSau.Location = new System.Drawing.Point(220, 0);
            this.btnSau.Name = "btnSau";
            this.btnSau.Size = new System.Drawing.Size(100, 45);
            this.btnSau.TabIndex = 2;
            this.btnSau.Text = ">";
            this.btnSau.UseVisualStyleBackColor = false;
            // 
            // btnCuoi
            // 
            this.btnCuoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnCuoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCuoi.ForeColor = System.Drawing.Color.White;
            this.btnCuoi.Location = new System.Drawing.Point(330, 0);
            this.btnCuoi.Name = "btnCuoi";
            this.btnCuoi.Size = new System.Drawing.Size(100, 45);
            this.btnCuoi.TabIndex = 3;
            this.btnCuoi.Text = ">|";
            this.btnCuoi.UseVisualStyleBackColor = false;
            // 
            // btnNopBai
            // 
            this.btnNopBai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnNopBai.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnNopBai.ForeColor = System.Drawing.Color.White;
            this.btnNopBai.Location = new System.Drawing.Point(30, 560);
            this.btnNopBai.Name = "btnNopBai";
            this.btnNopBai.Size = new System.Drawing.Size(440, 60);
            this.btnNopBai.TabIndex = 4;
            this.btnNopBai.Text = "NỘP BÀI";
            this.btnNopBai.UseVisualStyleBackColor = false;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.lblSoCau);
            this.pnlRight.Controls.Add(this.lblNoiDung);
            this.pnlRight.Controls.Add(this.pnlAnswers);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(500, 140);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(40);
            this.pnlRight.Size = new System.Drawing.Size(1100, 760);
            this.pnlRight.TabIndex = 0;
            // 
            // lblSoCau
            // 
            this.lblSoCau.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSoCau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblSoCau.Location = new System.Drawing.Point(38, 20);
            this.lblSoCau.Name = "lblSoCau";
            this.lblSoCau.Size = new System.Drawing.Size(100, 23);
            this.lblSoCau.TabIndex = 0;
            this.lblSoCau.Text = "Câu 1:";
            // 
            // lblNoiDung
            // 
            this.lblNoiDung.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblNoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblNoiDung.Location = new System.Drawing.Point(40, 90);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(900, 120);
            this.lblNoiDung.TabIndex = 1;
            this.lblNoiDung.Text = "Nội dung câu hỏi...";
            // 
            // pnlAnswers
            // 
            this.pnlAnswers.Controls.Add(this.rdoA);
            this.pnlAnswers.Controls.Add(this.rdoB);
            this.pnlAnswers.Controls.Add(this.rdoC);
            this.pnlAnswers.Controls.Add(this.rdoD);
            this.pnlAnswers.Location = new System.Drawing.Point(40, 230);
            this.pnlAnswers.Name = "pnlAnswers";
            this.pnlAnswers.Size = new System.Drawing.Size(900, 400);
            this.pnlAnswers.TabIndex = 2;
            // 
            // rdoA
            // 
            this.rdoA.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.rdoA.Location = new System.Drawing.Point(30, 20);
            this.rdoA.Name = "rdoA";
            this.rdoA.Size = new System.Drawing.Size(104, 24);
            this.rdoA.TabIndex = 0;
            this.rdoA.Text = "A. Đáp án A";
            // 
            // rdoB
            // 
            this.rdoB.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.rdoB.Location = new System.Drawing.Point(30, 100);
            this.rdoB.Name = "rdoB";
            this.rdoB.Size = new System.Drawing.Size(104, 24);
            this.rdoB.TabIndex = 1;
            this.rdoB.Text = "B. Đáp án B";
            // 
            // rdoC
            // 
            this.rdoC.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.rdoC.Location = new System.Drawing.Point(30, 180);
            this.rdoC.Name = "rdoC";
            this.rdoC.Size = new System.Drawing.Size(104, 24);
            this.rdoC.TabIndex = 2;
            this.rdoC.Text = "C. Đáp án C";
            // 
            // rdoD
            // 
            this.rdoD.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.rdoD.Location = new System.Drawing.Point(30, 260);
            this.rdoD.Name = "rdoD";
            this.rdoD.Size = new System.Drawing.Size(104, 24);
            this.rdoD.TabIndex = 3;
            this.rdoD.Text = "D. Đáp án D";
            // 
            // frmLamBai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.ClientSize = new System.Drawing.Size(1600, 900);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmLamBai";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Làm bài thi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlHeader.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlNavigation.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlAnswers.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTenTS;
        private System.Windows.Forms.Label lblMaMon;
        private System.Windows.Forms.Label lblSoCauHoi;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblTG;
        private System.Windows.Forms.Panel pnlGridCauHoi;
        private System.Windows.Forms.Panel pnlNavigation;
        private System.Windows.Forms.Button btnDau;
        private System.Windows.Forms.Button btnTruoc;
        private System.Windows.Forms.Button btnSau;
        private System.Windows.Forms.Button btnCuoi;
        private System.Windows.Forms.Button btnNopBai;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblSoCau;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.Panel pnlAnswers;
        private System.Windows.Forms.RadioButton rdoA;
        private System.Windows.Forms.RadioButton rdoB;
        private System.Windows.Forms.RadioButton rdoC;
        private System.Windows.Forms.RadioButton rdoD;
    }
}
