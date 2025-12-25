using QLCT.BusinessLogic;

namespace QLCT.Forms
{
    public partial class frmDoiMatKhau : Form
    {
        private readonly DangNhapBLL _dangNhapBLL = new();

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            // Set text khong dau
            this.Text = "Doi mat khau";
            lblTitle.Text = "DOI MAT KHAU";
            lblMatKhauCu.Text = "Mat khau cu:";
            lblMatKhauMoi.Text = "Mat khau moi:";
            lblXacNhan.Text = "Xac nhan mat khau:";
            chkHienMatKhau.Text = "Hien mat khau";
            btnDoiMatKhau.Text = "Doi mat khau";
            btnHuy.Text = "Huy";
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string matKhauCu = txtMatKhauCu.Text;
            string matKhauMoi = txtMatKhauMoi.Text;
            string xacNhan = txtXacNhan.Text;

            var (success, message) = _dangNhapBLL.DoiMatKhau(matKhauCu, matKhauMoi, xacNhan);

            if (success)
            {
                MessageBox.Show(message, "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show(message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            char passwordChar = chkHienMatKhau.Checked ? '\0' : '*';
            txtMatKhauCu.PasswordChar = passwordChar;
            txtMatKhauMoi.PasswordChar = passwordChar;
            txtXacNhan.PasswordChar = passwordChar;
        }
    }
}
