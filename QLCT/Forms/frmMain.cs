using QLCT.BusinessLogic;

namespace QLCT.Forms
{
    public partial class frmMain : Form
    {
        private readonly DangNhapBLL _dangNhapBLL = new();

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Set text khong dau
            this.Text = "He thong Quan ly Cay trong - QLCT";
            lblWelcome.Text = "HE THONG QUAN LY CO SO DU LIEU TRONG TROT";
            lblTrangThai.Text = "San sang";

            // Menu He thong
            mnuHeThong.Text = "He thong";
            mnuDoiMatKhau.Text = "Doi mat khau";
            mnuDangXuat.Text = "Dang xuat";
            mnuThoat.Text = "Thoat";

            // Menu Quan tri
            mnuQuanTri.Text = "Quan tri he thong";
            mnuCapHanhChinh.Text = "Cap hanh chinh";
            mnuDonVi.Text = "Don vi";
            mnuHoSo.Text = "Ho so nhan su";
            mnuTaiKhoan.Text = "Tai khoan";

            // Menu Trong trot
            mnuTrongTrot.Text = "Trong trot";
            mnuVungTrong.Text = "Vung trong";
            mnuDonViCoSo.Text = "Don vi co so";
            mnuSinhVatGayHai.Text = "Sinh vat gay hai";
            mnuSanPham.Text = "San pham";

            // Menu Bao cao
            mnuBaoCao.Text = "Bao cao";
            mnuThongKe.Text = "Thong ke";

            // Menu Tro giup
            mnuTroGiup.Text = "Tro giup";
            mnuHuongDan.Text = "Huong dan su dung";
            mnuThongTin.Text = "Thong tin phan mem";

            // Hien thi thong tin user
            if (DangNhapBLL.CurrentUser != null)
            {
                lblUser.Text = "Nguoi dung: " + (DangNhapBLL.CurrentUser.HoSo?.HoTen ?? DangNhapBLL.CurrentUser.TenDangNhap);
            }

            // Hien thi quyen
            if (DangNhapBLL.CurrentQuyen != null)
            {
                var quyen = DangNhapBLL.CurrentQuyen;
                var quyenList = new List<string>();
                if (quyen.Them) quyenList.Add("Them");
                if (quyen.Sua) quyenList.Add("Sua");
                if (quyen.Xoa) quyenList.Add("Xoa");
                if (quyen.XemLichSu) quyenList.Add("Xem LS");
                lblQuyen.Text = "Quyen: " + string.Join(", ", quyenList);
            }

            // Phan quyen menu
            SetMenuPermissions();
        }

        private void SetMenuPermissions()
        {
            bool coQuyenXoa = DangNhapBLL.CoQuyen("xoa");
            mnuTaiKhoan.Visible = coQuyenXoa;
        }

        private void OpenChildForm(Form childForm)
        {
            childForm.MdiParent = this;
            childForm.Show();
        }

        #region Menu He thong

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            using var frm = new frmDoiMatKhau();
            frm.ShowDialog();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Ban co chac muon dang xuat?",
                "Xac nhan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _dangNhapBLL.DangXuat();
                this.Hide();

                var frmLogin = new frmDangNhap();
                frmLogin.FormClosed += (s, args) => this.Close();
                frmLogin.Show();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Ban co chac muon thoat?",
                "Xac nhan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _dangNhapBLL.DangXuat();
                Application.Exit();
            }
        }

        #endregion

        #region Menu Quan tri

        private void mnuCapHanhChinh_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuc nang dang phat trien!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuDonVi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuc nang dang phat trien!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuHoSo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuc nang dang phat trien!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuc nang dang phat trien!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Menu Trong trot

        private void mnuVungTrong_Click(object sender, EventArgs e)
        {
            var frm = new frmVungTrong();
            OpenChildForm(frm);
        }

        private void mnuDonViCoSo_Click(object sender, EventArgs e)
        {
            var frm = new frmDonViCoSo();
            OpenChildForm(frm);
        }

        private void mnuSinhVatGayHai_Click(object sender, EventArgs e)
        {
            var frm = new frmSinhVatGayHai();
            OpenChildForm(frm);
        }

        private void mnuSanPham_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuc nang dang phat trien!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Menu Bao cao

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuc nang dang phat trien!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Menu Tro giup

        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "HE THONG QUAN LY CO SO DU LIEU TRONG TROT\n\n" +
                "Phien ban: 1.0.0\n" +
                "Cong nghe: C# .NET 10 + SQL Server\n\n" +
                "(c) 2024 - QLCT",
                "Thong tin phan mem",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DangNhapBLL.DaDangNhap)
            {
                _dangNhapBLL.DangXuat();
            }
        }
    }
}
