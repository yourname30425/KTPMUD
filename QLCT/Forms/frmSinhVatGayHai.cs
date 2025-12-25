using QLCT.BusinessLogic;
using QLCT.Models;

namespace QLCT.Forms
{
    public partial class frmSinhVatGayHai : Form
    {
        private readonly SinhVatGayHaiBLL _bll = new();
        private bool _isAddMode = false;

        public frmSinhVatGayHai()
        {
            InitializeComponent();
        }

        private void frmSinhVatGayHai_Load(object sender, EventArgs e)
        {
            LoadData();
            SetFormState(false);
        }

        private void LoadData()
        {
            try
            {
                dgvData.DataSource = _bll.GetAll();
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("L?i: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (dgvData.Columns.Count > 0)
            {
                dgvData.Columns["ID"].HeaderText = "ID";
                dgvData.Columns["ID"].Width = 60;
                dgvData.Columns["Ten"].HeaderText = "Tên sinh v?t";
                dgvData.Columns["MoTa"].HeaderText = "Mô t?";
            }
        }

        private void SetFormState(bool isEditing)
        {
            txtTen.Enabled = isEditing;
            txtMoTa.Enabled = isEditing;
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
            txtMoTa.Text = "";
        }

        private void LoadFormFromGrid()
        {
            if (dgvData.CurrentRow != null)
            {
                var row = dgvData.CurrentRow;
                txtID.Text = row.Cells["ID"].Value?.ToString() ?? "";
                txtTen.Text = row.Cells["Ten"].Value?.ToString() ?? "";
                txtMoTa.Text = row.Cells["MoTa"].Value?.ToString() ?? "";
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
                MessageBox.Show("Ch?n b?n ghi c?n s?a!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Ch?n b?n ghi c?n xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("B?n có ch?c mu?n xóa sinh v?t gây h?i này?", "Xác nh?n", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var (success, message) = _bll.Delete(int.Parse(txtID.Text));
                    MessageBox.Show(message, success ? "Thành công" : "L?i", MessageBoxButtons.OK,
                        success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                    if (success) { LoadData(); ClearForm(); }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("L?i: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTen.Text))
                {
                    MessageBox.Show("Vui lòng nh?p tên sinh v?t!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTen.Focus();
                    return;
                }

                var entity = new SinhVatGayHai
                {
                    Ten = txtTen.Text.Trim(),
                    MoTa = txtMoTa.Text.Trim()
                };

                if (!_isAddMode && !string.IsNullOrEmpty(txtID.Text))
                    entity.ID = int.Parse(txtID.Text);

                var (success, message) = _isAddMode ? _bll.Insert(entity) : _bll.Update(entity);
                MessageBox.Show(message, success ? "Thành công" : "L?i", MessageBoxButtons.OK,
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
                MessageBox.Show("L?i: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("L?i: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            LoadData();
            ClearForm();
        }
    }
}
