using QLCT.BusinessLogic;
using QLCT.Models;

namespace QLCT.Forms
{
    public partial class frmDonViCoSo : Form
    {
        private readonly DonViCoSoBLL _bll = new();
        private readonly VungTrongBLL _vungTrongBLL = new();
        private bool _isAddMode = false;

        public frmDonViCoSo()
        {
            InitializeComponent();
        }

        private void frmDonViCoSo_Load(object sender, EventArgs e)
        {
            LoadVungTrong();
            LoadData();
            SetFormState(false);
        }

        private void LoadVungTrong()
        {
            try
            {
                var list = _vungTrongBLL.GetAll();
                cboVungTrong.DataSource = list;
                cboVungTrong.DisplayMember = "Ten";
                cboVungTrong.ValueMember = "ID";
                cboVungTrong.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi load vung trong: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                dgvData.DataSource = _bll.GetAll();
                if (dgvData.Columns.Contains("VungTrong"))
                    dgvData.Columns["VungTrong"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetFormState(bool isEditing)
        {
            txtTen.Enabled = isEditing;
            txtTieuChuan.Enabled = isEditing;
            cboVungTrong.Enabled = isEditing;
            txtToaDo.Enabled = isEditing;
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
            txtTieuChuan.Text = "";
            cboVungTrong.SelectedIndex = -1;
            txtToaDo.Text = "";
        }

        private void LoadFormFromGrid()
        {
            if (dgvData.CurrentRow != null)
            {
                var row = dgvData.CurrentRow;
                txtID.Text = row.Cells["ID"].Value?.ToString() ?? "";
                txtTen.Text = row.Cells["Ten"].Value?.ToString() ?? "";
                txtTieuChuan.Text = row.Cells["TieuChuan"].Value?.ToString() ?? "";
                txtToaDo.Text = row.Cells["ToaDo"].Value?.ToString() ?? "";
                
                if (row.Cells["VungTrongID"].Value != DBNull.Value && row.Cells["VungTrongID"].Value != null)
                    cboVungTrong.SelectedValue = Convert.ToInt32(row.Cells["VungTrongID"].Value);
                else
                    cboVungTrong.SelectedIndex = -1;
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
                var entity = new DonViCoSo
                {
                    Ten = txtTen.Text.Trim(),
                    TieuChuan = txtTieuChuan.Text.Trim(),
                    VungTrongID = cboVungTrong.SelectedValue != null ? (int?)Convert.ToInt32(cboVungTrong.SelectedValue) : null,
                    ToaDo = txtToaDo.Text.Trim()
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
