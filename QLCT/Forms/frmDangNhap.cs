using QLCT.BusinessLogic;

namespace QLCT.Forms
{
    public partial class frmDangNhap : Form
    {
        private readonly DangNhapBLL _dangNhapBLL = new();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // Set text khong dau de tranh loi font
            this.Text = "Dang nhap - QLCT";
            lblHeaderTitle.Text = "HE THONG QUAN LY CAY TRONG";
            lblTitle.Text = "DANG NHAP HE THONG";
            lblTenDangNhap.Text = "Ten dang nhap:";
            lblMatKhau.Text = "Mat khau:";
            chkHienMatKhau.Text = "Hien mat khau";
            btnDangNhap.Text = "Dang nhap";
            btnThoat.Text = "Thoat";
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            try
            {
                var (success, message) = _dangNhapBLL.DangNhap(tenDangNhap, matKhau);

                if (success)
                {
                    MessageBox.Show(message, "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.Hide();
                    var frmMain = new frmMain();
                    frmMain.FormClosed += (s, args) => this.Close();
                    frmMain.Show();
                }
                else
                {
                    MessageBox.Show(message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.Focus();
                    txtMatKhau.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi ket noi database: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Ban co chac muon thoat?",
                "Xac nhan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = chkHienMatKhau.Checked ? '\0' : '*';
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }
    }
}
