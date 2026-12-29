namespace QuanLyLichHen
{
    partial class frmLichHen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMaLH = new System.Windows.Forms.Label();
            this.txtMaLH = new System.Windows.Forms.TextBox();
            this.lblBenhNhan = new System.Windows.Forms.Label();
            this.cboBenhNhan = new System.Windows.Forms.ComboBox();
            this.lblBacSi = new System.Windows.Forms.Label();
            this.cboBacSi = new System.Windows.Forms.ComboBox();
            this.lblNgayKham = new System.Windows.Forms.Label();
            this.dtpNgayKham = new System.Windows.Forms.DateTimePicker();
            this.lblGioKham = new System.Windows.Forms.Label();
            this.cboGioKham = new System.Windows.Forms.ComboBox();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpTrangThai = new System.Windows.Forms.GroupBox();
            this.btnChoKham = new System.Windows.Forms.Button();
            this.btnDaKham = new System.Windows.Forms.Button();
            this.btnDaHuy = new System.Windows.Forms.Button();
            this.dgvLichHen = new System.Windows.Forms.DataGridView();
            this.grpTrangThai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichHen)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.Location = new System.Drawing.Point(295, 9);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(335, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "ĐẶT LỊCH HẸN KHÁM BỆNH";
            // 
            // lblMaLH
            // 
            this.lblMaLH.AutoSize = true;
            this.lblMaLH.Location = new System.Drawing.Point(38, 58);
            this.lblMaLH.Name = "lblMaLH";
            this.lblMaLH.Size = new System.Drawing.Size(94, 19);
            this.lblMaLH.TabIndex = 1;
            this.lblMaLH.Text = "Mã lịch hẹn:";
            // 
            // txtMaLH
            // 
            this.txtMaLH.Location = new System.Drawing.Point(156, 55);
            this.txtMaLH.Name = "txtMaLH";
            this.txtMaLH.Size = new System.Drawing.Size(189, 27);
            this.txtMaLH.TabIndex = 2;
            // 
            // lblBenhNhan
            // 
            this.lblBenhNhan.AutoSize = true;
            this.lblBenhNhan.Location = new System.Drawing.Point(38, 108);
            this.lblBenhNhan.Name = "lblBenhNhan";
            this.lblBenhNhan.Size = new System.Drawing.Size(84, 19);
            this.lblBenhNhan.TabIndex = 3;
            this.lblBenhNhan.Text = "Bệnh nhân:";
            // 
            // cboBenhNhan
            // 
            this.cboBenhNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBenhNhan.FormattingEnabled = true;
            this.cboBenhNhan.Location = new System.Drawing.Point(156, 105);
            this.cboBenhNhan.Name = "cboBenhNhan";
            this.cboBenhNhan.Size = new System.Drawing.Size(189, 27);
            this.cboBenhNhan.TabIndex = 4;
            // 
            // lblBacSi
            // 
            this.lblBacSi.AutoSize = true;
            this.lblBacSi.Location = new System.Drawing.Point(38, 159);
            this.lblBacSi.Name = "lblBacSi";
            this.lblBacSi.Size = new System.Drawing.Size(56, 19);
            this.lblBacSi.TabIndex = 5;
            this.lblBacSi.Text = "Bác sĩ:";
            // 
            // cboBacSi
            // 
            this.cboBacSi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBacSi.FormattingEnabled = true;
            this.cboBacSi.Location = new System.Drawing.Point(156, 159);
            this.cboBacSi.Name = "cboBacSi";
            this.cboBacSi.Size = new System.Drawing.Size(189, 27);
            this.cboBacSi.TabIndex = 6;
            // 
            // lblNgayKham
            // 
            this.lblNgayKham.AutoSize = true;
            this.lblNgayKham.Location = new System.Drawing.Point(471, 58);
            this.lblNgayKham.Name = "lblNgayKham";
            this.lblNgayKham.Size = new System.Drawing.Size(89, 19);
            this.lblNgayKham.TabIndex = 7;
            this.lblNgayKham.Text = "Ngày khám:";
            // 
            // dtpNgayKham
            // 
            this.dtpNgayKham.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayKham.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayKham.Location = new System.Drawing.Point(580, 55);
            this.dtpNgayKham.Name = "dtpNgayKham";
            this.dtpNgayKham.Size = new System.Drawing.Size(183, 27);
            this.dtpNgayKham.TabIndex = 8;
            // 
            // lblGioKham
            // 
            this.lblGioKham.AutoSize = true;
            this.lblGioKham.Location = new System.Drawing.Point(471, 108);
            this.lblGioKham.Name = "lblGioKham";
            this.lblGioKham.Size = new System.Drawing.Size(80, 19);
            this.lblGioKham.TabIndex = 9;
            this.lblGioKham.Text = "Giờ khám:";
            // 
            // cboGioKham
            // 
            this.cboGioKham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioKham.FormattingEnabled = true;
            this.cboGioKham.Location = new System.Drawing.Point(580, 105);
            this.cboGioKham.Name = "cboGioKham";
            this.cboGioKham.Size = new System.Drawing.Size(183, 27);
            this.cboGioKham.TabIndex = 10;
            // 
            // lblLyDo
            // 
            this.lblLyDo.AutoSize = true;
            this.lblLyDo.Location = new System.Drawing.Point(471, 162);
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.Size = new System.Drawing.Size(93, 19);
            this.lblLyDo.TabIndex = 11;
            this.lblLyDo.Text = "Lý do khám:";
            // 
            // txtLyDo
            // 
            this.txtLyDo.Location = new System.Drawing.Point(580, 159);
            this.txtLyDo.Multiline = true;
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Size = new System.Drawing.Size(183, 53);
            this.txtLyDo.TabIndex = 12;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(38, 219);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(152, 19);
            this.lblTrangThai.TabIndex = 13;
            this.lblTrangThai.Text = "Trạng thái: Chờ khám";
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(47, 279);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 31);
            this.btnThem.TabIndex = 14;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(128, 279);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(75, 31);
            this.btnLuu.TabIndex = 14;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(209, 279);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 31);
            this.btnSua.TabIndex = 14;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(290, 279);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 31);
            this.btnXoa.TabIndex = 14;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(371, 279);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 31);
            this.btnThoat.TabIndex = 14;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // grpTrangThai
            // 
            this.grpTrangThai.Controls.Add(this.btnDaHuy);
            this.grpTrangThai.Controls.Add(this.btnDaKham);
            this.grpTrangThai.Controls.Add(this.btnChoKham);
            this.grpTrangThai.Location = new System.Drawing.Point(532, 246);
            this.grpTrangThai.Name = "grpTrangThai";
            this.grpTrangThai.Size = new System.Drawing.Size(354, 83);
            this.grpTrangThai.TabIndex = 15;
            this.grpTrangThai.TabStop = false;
            this.grpTrangThai.Text = "Cập nhật trạng thái";
            // 
            // btnChoKham
            // 
            this.btnChoKham.Location = new System.Drawing.Point(23, 37);
            this.btnChoKham.Name = "btnChoKham";
            this.btnChoKham.Size = new System.Drawing.Size(90, 31);
            this.btnChoKham.TabIndex = 0;
            this.btnChoKham.Text = "Chờ khám";
            this.btnChoKham.UseVisualStyleBackColor = true;
            this.btnChoKham.Click += new System.EventHandler(this.btnTrangThai_Click);
            // 
            // btnDaKham
            // 
            this.btnDaKham.Location = new System.Drawing.Point(130, 37);
            this.btnDaKham.Name = "btnDaKham";
            this.btnDaKham.Size = new System.Drawing.Size(90, 31);
            this.btnDaKham.TabIndex = 0;
            this.btnDaKham.Text = "Đã khám";
            this.btnDaKham.UseVisualStyleBackColor = true;
            this.btnDaKham.Click += new System.EventHandler(this.btnTrangThai_Click);
            // 
            // btnDaHuy
            // 
            this.btnDaHuy.Location = new System.Drawing.Point(240, 37);
            this.btnDaHuy.Name = "btnDaHuy";
            this.btnDaHuy.Size = new System.Drawing.Size(90, 31);
            this.btnDaHuy.TabIndex = 0;
            this.btnDaHuy.Text = "Đã hủy";
            this.btnDaHuy.UseVisualStyleBackColor = true;
            this.btnDaHuy.Click += new System.EventHandler(this.btnTrangThai_Click);
            // 
            // dgvLichHen
            // 
            this.dgvLichHen.AllowUserToAddRows = false;
            this.dgvLichHen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichHen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichHen.Location = new System.Drawing.Point(30, 335);
            this.dgvLichHen.Name = "dgvLichHen";
            this.dgvLichHen.ReadOnly = true;
            this.dgvLichHen.RowHeadersWidth = 51;
            this.dgvLichHen.RowTemplate.Height = 24;
            this.dgvLichHen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichHen.Size = new System.Drawing.Size(904, 128);
            this.dgvLichHen.TabIndex = 16;
            this.dgvLichHen.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLichHen_CellClick);
            // 
            // frmLichHen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(958, 470);
            this.Controls.Add(this.dgvLichHen);
            this.Controls.Add(this.grpTrangThai);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.lblLyDo);
            this.Controls.Add(this.cboGioKham);
            this.Controls.Add(this.lblGioKham);
            this.Controls.Add(this.dtpNgayKham);
            this.Controls.Add(this.lblNgayKham);
            this.Controls.Add(this.cboBacSi);
            this.Controls.Add(this.lblBacSi);
            this.Controls.Add(this.cboBenhNhan);
            this.Controls.Add(this.lblBenhNhan);
            this.Controls.Add(this.txtMaLH);
            this.Controls.Add(this.lblMaLH);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmLichHen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đặt lịch hẹn khám bệnh";
            this.Load += new System.EventHandler(this.frmLichHen_Load);
            this.grpTrangThai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichHen)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMaLH;
        private System.Windows.Forms.TextBox txtMaLH;
        private System.Windows.Forms.Label lblBenhNhan;
        private System.Windows.Forms.ComboBox cboBenhNhan;
        private System.Windows.Forms.Label lblBacSi;
        private System.Windows.Forms.ComboBox cboBacSi;
        private System.Windows.Forms.Label lblNgayKham;
        private System.Windows.Forms.DateTimePicker dtpNgayKham;
        private System.Windows.Forms.Label lblGioKham;
        private System.Windows.Forms.ComboBox cboGioKham;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.GroupBox grpTrangThai;
        private System.Windows.Forms.Button btnDaHuy;
        private System.Windows.Forms.Button btnDaKham;
        private System.Windows.Forms.Button btnChoKham;
        private System.Windows.Forms.DataGridView dgvLichHen;
    }
}