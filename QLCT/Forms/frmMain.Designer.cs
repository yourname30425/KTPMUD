namespace QLCT.Forms
{
    partial class frmMain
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
            menuStrip = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanTri = new ToolStripMenuItem();
            mnuCapHanhChinh = new ToolStripMenuItem();
            mnuDonVi = new ToolStripMenuItem();
            mnuHoSo = new ToolStripMenuItem();
            mnuTaiKhoan = new ToolStripMenuItem();
            mnuTrongTrot = new ToolStripMenuItem();
            mnuVungTrong = new ToolStripMenuItem();
            mnuDonViCoSo = new ToolStripMenuItem();
            mnuSinhVatGayHai = new ToolStripMenuItem();
            mnuSanPham = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuHuongDan = new ToolStripMenuItem();
            mnuThongTin = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblUser = new ToolStripStatusLabel();
            lblQuyen = new ToolStripStatusLabel();
            pnlHeader = new Panel();
            lblWelcome = new Label();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.BackColor = Color.FromArgb(0, 123, 255);
            menuStrip.Font = new Font("Segoe UI", 10F);
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanTri, mnuTrongTrot, mnuBaoCao, mnuTroGiup });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 3, 0, 3);
            menuStrip.Size = new Size(1143, 33);
            menuStrip.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDoiMatKhau, toolStripSeparator1, mnuDangXuat, mnuThoat });
            mnuHeThong.ForeColor = Color.White;
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(96, 27);
            mnuHeThong.Text = "He thong";
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(197, 28);
            mnuDoiMatKhau.Text = "Doi mat khau";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(194, 6);
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(197, 28);
            mnuDangXuat.Text = "Dang xuat";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(197, 28);
            mnuThoat.Text = "Thoat";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanTri
            // 
            mnuQuanTri.DropDownItems.AddRange(new ToolStripItem[] { mnuCapHanhChinh, mnuDonVi, mnuHoSo, mnuTaiKhoan });
            mnuQuanTri.ForeColor = Color.White;
            mnuQuanTri.Name = "mnuQuanTri";
            mnuQuanTri.Size = new Size(87, 27);
            mnuQuanTri.Text = "Quan tri";
            // 
            // mnuCapHanhChinh
            // 
            mnuCapHanhChinh.Name = "mnuCapHanhChinh";
            mnuCapHanhChinh.Size = new Size(215, 28);
            mnuCapHanhChinh.Text = "Cap hanh chinh";
            mnuCapHanhChinh.Click += mnuCapHanhChinh_Click;
            // 
            // mnuDonVi
            // 
            mnuDonVi.Name = "mnuDonVi";
            mnuDonVi.Size = new Size(215, 28);
            mnuDonVi.Text = "Don vi";
            mnuDonVi.Click += mnuDonVi_Click;
            // 
            // mnuHoSo
            // 
            mnuHoSo.Name = "mnuHoSo";
            mnuHoSo.Size = new Size(215, 28);
            mnuHoSo.Text = "Ho so nhan su";
            mnuHoSo.Click += mnuHoSo_Click;
            // 
            // mnuTaiKhoan
            // 
            mnuTaiKhoan.Name = "mnuTaiKhoan";
            mnuTaiKhoan.Size = new Size(215, 28);
            mnuTaiKhoan.Text = "Tai khoan";
            mnuTaiKhoan.Click += mnuTaiKhoan_Click;
            // 
            // mnuTrongTrot
            // 
            mnuTrongTrot.DropDownItems.AddRange(new ToolStripItem[] { mnuVungTrong, mnuDonViCoSo, mnuSinhVatGayHai, mnuSanPham });
            mnuTrongTrot.ForeColor = Color.White;
            mnuTrongTrot.Name = "mnuTrongTrot";
            mnuTrongTrot.Size = new Size(101, 27);
            mnuTrongTrot.Text = "Trong trot";
            // 
            // mnuVungTrong
            // 
            mnuVungTrong.Name = "mnuVungTrong";
            mnuVungTrong.Size = new Size(224, 28);
            mnuVungTrong.Text = "Vung trong";
            mnuVungTrong.Click += mnuVungTrong_Click;
            // 
            // mnuDonViCoSo
            // 
            mnuDonViCoSo.Name = "mnuDonViCoSo";
            mnuDonViCoSo.Size = new Size(224, 28);
            mnuDonViCoSo.Text = "Don vi co so";
            mnuDonViCoSo.Click += mnuDonViCoSo_Click;
            // 
            // mnuSinhVatGayHai
            // 
            mnuSinhVatGayHai.Name = "mnuSinhVatGayHai";
            mnuSinhVatGayHai.Size = new Size(224, 28);
            mnuSinhVatGayHai.Text = "Sinh vat gay hai";
            mnuSinhVatGayHai.Click += mnuSinhVatGayHai_Click;
            // 
            // mnuSanPham
            // 
            mnuSanPham.Name = "mnuSanPham";
            mnuSanPham.Size = new Size(224, 28);
            mnuSanPham.Text = "San pham";
            mnuSanPham.Click += mnuSanPham_Click;
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe });
            mnuBaoCao.ForeColor = Color.White;
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Size = new Size(85, 27);
            mnuBaoCao.Text = "Bao cao";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Size = new Size(165, 28);
            mnuThongKe.Text = "Thong ke";
            mnuThongKe.Click += mnuThongKe_Click;
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDan, mnuThongTin });
            mnuTroGiup.ForeColor = Color.White;
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(87, 27);
            mnuTroGiup.Text = "Tro giup";
            // 
            // mnuHuongDan
            // 
            mnuHuongDan.Name = "mnuHuongDan";
            mnuHuongDan.Size = new Size(180, 28);
            mnuHuongDan.Text = "Huong dan";
            // 
            // mnuThongTin
            // 
            mnuThongTin.Name = "mnuThongTin";
            mnuThongTin.Size = new Size(180, 28);
            mnuThongTin.Text = "Thong tin";
            mnuThongTin.Click += mnuThongTin_Click;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblUser, lblQuyen });
            statusStrip.Location = new Point(0, 770);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(1143, 30);
            statusStrip.TabIndex = 1;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(68, 24);
            lblTrangThai.Text = "San sang";
            // 
            // lblUser
            // 
            lblUser.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(95, 24);
            lblUser.Text = "Nguoi dung:";
            // 
            // lblQuyen
            // 
            lblQuyen.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblQuyen.Name = "lblQuyen";
            lblQuyen.Size = new Size(58, 24);
            lblQuyen.Text = "Quyen:";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(240, 244, 247);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 33);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1143, 67);
            pnlHeader.TabIndex = 2;
            // 
            // lblWelcome
            // 
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(0, 123, 255);
            lblWelcome.Location = new Point(0, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(1143, 67);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "HE THONG QUAN LY TRONG TROT";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1143, 800);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QLCT - Quan ly cay trong";
            WindowState = FormWindowState.Maximized;
            FormClosing += frmMain_FormClosing;
            Load += frmMain_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanTri;
        private ToolStripMenuItem mnuCapHanhChinh;
        private ToolStripMenuItem mnuDonVi;
        private ToolStripMenuItem mnuHoSo;
        private ToolStripMenuItem mnuTaiKhoan;
        private ToolStripMenuItem mnuTrongTrot;
        private ToolStripMenuItem mnuVungTrong;
        private ToolStripMenuItem mnuDonViCoSo;
        private ToolStripMenuItem mnuSinhVatGayHai;
        private ToolStripMenuItem mnuSanPham;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuHuongDan;
        private ToolStripMenuItem mnuThongTin;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblUser;
        private ToolStripStatusLabel lblQuyen;
        private Panel pnlHeader;
        private Label lblWelcome;
    }
}
