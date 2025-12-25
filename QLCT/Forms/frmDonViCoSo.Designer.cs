namespace QLCT.Forms
{
    partial class frmDonViCoSo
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
            pnlTop = new Panel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            lblTitle = new Label();
            pnlDetail = new Panel();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtToaDo = new TextBox();
            lblToaDo = new Label();
            cboVungTrong = new ComboBox();
            lblVungTrong = new Label();
            txtTieuChuan = new TextBox();
            lblTieuChuan = new Label();
            txtTen = new TextBox();
            lblTen = new Label();
            txtID = new TextBox();
            lblID = new Label();
            dgvData = new DataGridView();
            pnlTop.SuspendLayout();
            pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(23, 162, 184);
            pnlTop.Controls.Add(btnTimKiem);
            pnlTop.Controls.Add(txtTimKiem);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1029, 80);
            pnlTop.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTimKiem.BackColor = Color.White;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Location = new Point(924, 20);
            btnTimKiem.Margin = new Padding(3, 4, 3, 4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(90, 40);
            btnTimKiem.TabIndex = 5;
            btnTimKiem.Text = "Tim kiem";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Location = new Point(689, 26);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhap ten co so...";
            txtTimKiem.Size = new Size(228, 27);
            txtTimKiem.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(14, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(270, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUAN LY DON VI CO SO";
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.FromArgb(240, 244, 247);
            pnlDetail.Controls.Add(btnHuy);
            pnlDetail.Controls.Add(btnLuu);
            pnlDetail.Controls.Add(btnThem);
            pnlDetail.Controls.Add(btnSua);
            pnlDetail.Controls.Add(btnXoa);
            pnlDetail.Controls.Add(txtToaDo);
            pnlDetail.Controls.Add(lblToaDo);
            pnlDetail.Controls.Add(cboVungTrong);
            pnlDetail.Controls.Add(lblVungTrong);
            pnlDetail.Controls.Add(txtTieuChuan);
            pnlDetail.Controls.Add(lblTieuChuan);
            pnlDetail.Controls.Add(txtTen);
            pnlDetail.Controls.Add(lblTen);
            pnlDetail.Controls.Add(txtID);
            pnlDetail.Controls.Add(lblID);
            pnlDetail.Dock = DockStyle.Bottom;
            pnlDetail.Location = new Point(0, 433);
            pnlDetail.Margin = new Padding(3, 4, 3, 4);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(1029, 250);
            pnlDetail.TabIndex = 1;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(108, 117, 125);
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(903, 183);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(91, 47);
            btnHuy.TabIndex = 14;
            btnHuy.Text = "Huy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(0, 123, 255);
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(800, 183);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(91, 47);
            btnLuu.TabIndex = 13;
            btnLuu.Text = "Luu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(286, 183);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(80, 47);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(255, 193, 7);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.Black;
            btnSua.Location = new Point(188, 183);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(80, 47);
            btnSua.TabIndex = 11;
            btnSua.Text = "Sua";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(40, 167, 69);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(80, 183);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(80, 47);
            btnThem.TabIndex = 10;
            btnThem.Text = "Them";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtToaDo
            // 
            txtToaDo.Location = new Point(663, 127);
            txtToaDo.Margin = new Padding(3, 4, 3, 4);
            txtToaDo.Name = "txtToaDo";
            txtToaDo.PlaceholderText = "VD: 12.6789, 108.0378";
            txtToaDo.Size = new Size(331, 27);
            txtToaDo.TabIndex = 9;
            // 
            // lblToaDo
            // 
            lblToaDo.AutoSize = true;
            lblToaDo.Location = new Point(594, 131);
            lblToaDo.Name = "lblToaDo";
            lblToaDo.Size = new Size(54, 20);
            lblToaDo.TabIndex = 0;
            lblToaDo.Text = "Toa do:";
            // 
            // cboVungTrong
            // 
            cboVungTrong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVungTrong.FormattingEnabled = true;
            cboVungTrong.Location = new Point(343, 127);
            cboVungTrong.Margin = new Padding(3, 4, 3, 4);
            cboVungTrong.Name = "cboVungTrong";
            cboVungTrong.Size = new Size(228, 28);
            cboVungTrong.TabIndex = 8;
            // 
            // lblVungTrong
            // 
            lblVungTrong.AutoSize = true;
            lblVungTrong.Location = new Point(274, 131);
            lblVungTrong.Name = "lblVungTrong";
            lblVungTrong.Size = new Size(55, 20);
            lblVungTrong.TabIndex = 0;
            lblVungTrong.Text = "V.trong:";
            // 
            // txtTieuChuan
            // 
            txtTieuChuan.Location = new Point(80, 127);
            txtTieuChuan.Margin = new Padding(3, 4, 3, 4);
            txtTieuChuan.Name = "txtTieuChuan";
            txtTieuChuan.PlaceholderText = "VD: VietGAP, ISO...";
            txtTieuChuan.Size = new Size(171, 27);
            txtTieuChuan.TabIndex = 7;
            // 
            // lblTieuChuan
            // 
            lblTieuChuan.AutoSize = true;
            lblTieuChuan.Location = new Point(23, 131);
            lblTieuChuan.Name = "lblTieuChuan";
            lblTieuChuan.Size = new Size(57, 20);
            lblTieuChuan.TabIndex = 0;
            lblTieuChuan.Text = "T.chuan:";
            // 
            // txtTen
            // 
            txtTen.Location = new Point(229, 29);
            txtTen.Margin = new Padding(3, 4, 3, 4);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(765, 27);
            txtTen.TabIndex = 5;
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(171, 33);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(35, 20);
            lblTen.TabIndex = 0;
            lblTen.Text = "Ten:";
            // 
            // txtID
            // 
            txtID.Location = new Point(80, 29);
            txtID.Margin = new Padding(3, 4, 3, 4);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(68, 27);
            txtID.TabIndex = 4;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(23, 33);
            lblID.Name = "lblID";
            lblID.Size = new Size(27, 20);
            lblID.TabIndex = 0;
            lblID.Text = "ID:";
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.BackgroundColor = Color.White;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Dock = DockStyle.Fill;
            dgvData.Location = new Point(0, 80);
            dgvData.Margin = new Padding(3, 4, 3, 4);
            dgvData.MultiSelect = false;
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 51;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(1029, 353);
            dgvData.TabIndex = 2;
            dgvData.CellClick += dgvData_CellClick;
            // 
            // frmDonViCoSo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 683);
            Controls.Add(dgvData);
            Controls.Add(pnlDetail);
            Controls.Add(pnlTop);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmDonViCoSo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quan ly Don vi Co so";
            Load += frmDonViCoSo_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblTitle;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Panel pnlDetail;
        private Label lblID;
        private TextBox txtID;
        private Label lblTen;
        private TextBox txtTen;
        private Label lblTieuChuan;
        private TextBox txtTieuChuan;
        private Label lblVungTrong;
        private ComboBox cboVungTrong;
        private Label lblToaDo;
        private TextBox txtToaDo;
        private Button btnLuu;
        private Button btnHuy;
        private DataGridView dgvData;
    }
}
