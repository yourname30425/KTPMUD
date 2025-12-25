using QLCT.BusinessLogic;
using QLCT.Models;

namespace QLCT.Forms
{
    public partial class frmVungTrong : Form
    {
        private readonly VungTrongBLL _bll = new();
        private bool _isAddMode = false;

        public frmVungTrong()
        {
            InitializeComponent();
        }

        private void frmVungTrong_Load(object sender, EventArgs e)
        {
            LoadData();
            SetFormState(false);
        }

        private void LoadData()
        {
            try
            {
                dgvData.DataSource = _bll.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetFormState(bool isEditing)
        {
            txtTen.Enabled = isEditing;
            txtDiaChi.Enabled = isEditing;
            txtLienHe.Enabled = isEditing;
            txtQuyMo.Enabled = isEditing;
            btnLuu.Enabled = isEditing;
            btnHuy.Enabled = isEditing;
            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing;
            btnXoa.Enabled = !isEditing;
            dgvData.Enabled = !isEditing;
        }

        private void ClearForm()
        {
            txtID.Text = "";
            txtTen.Text = "";
            txtDiaChi.Text = "";
            txtLienHe.Text = "";
            txtQuyMo.Text = "";
        }

        private void LoadFormFromGrid()
        {
            if (dgvData.CurrentRow != null)
            {
                var row = dgvData.CurrentRow;
                txtID.Text = row.Cells["ID"].Value?.ToString() ?? "";
                txtTen.Text = row.Cells["Ten"].Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
                txtLienHe.Text = row.Cells["LienHe"].Value?.ToString() ?? "";
                txtQuyMo.Text = row.Cells["QuyMo"].Value?.ToString() ?? "";
            }
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) LoadFormFromGrid();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAddMode = true;
            ClearForm();
            SetFormState(true);
            txtTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Chon ban ghi can sua!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _isAddMode = false;
            SetFormState(true);
            txtTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Chon ban ghi can xoa!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Ban co chac muon xoa?", "Xac nhan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var (success, message) = _bll.Delete(int.Parse(txtID.Text));
                    MessageBox.Show(message, success ? "Thanh cong" : "Loi", MessageBoxButtons.OK, 
                        success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                    if (success) { LoadData(); ClearForm(); }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Loi: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var entity = new VungTrong
                {
                    Ten = txtTen.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim(),
                    LienHe = txtLienHe.Text.Trim(),
                    QuyMo = txtQuyMo.Text.Trim()
                };

                if (!_isAddMode && !string.IsNullOrEmpty(txtID.Text))
                    entity.ID = int.Parse(txtID.Text);

                var (success, message) = _isAddMode ? _bll.Insert(entity) : _bll.Update(entity);
                MessageBox.Show(message, success ? "Thanh cong" : "Loi", MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                if (success)
                {
                    LoadData();
                    ClearForm();
                    SetFormState(false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormState(false);
            LoadFormFromGrid();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                dgvData.DataSource = string.IsNullOrEmpty(keyword) ? _bll.GetAll() : _bll.Search(keyword);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
