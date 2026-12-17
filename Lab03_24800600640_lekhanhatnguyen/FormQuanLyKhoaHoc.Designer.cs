using System.Xml.Linq;

namespace Lab03_24800600640_lekhanhatnguyen
{
    partial class FormQuanLyKhoaHoc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormQuanLyKhoaHoc));
            lblMaKH = new Label();
            lblTenKH = new Label();
            lblSoTinChi = new Label();
            txtMaKH = new TextBox();
            txtTenKH = new TextBox();
            nudSoTinChi = new NumericUpDown();
            btnThem = new Button();
            lblDanhSach = new Label();
            lstKhoaHoc = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            SuspendLayout();
            // 
            // lblMaKH
            // 
            lblMaKH.AutoSize = true;
            lblMaKH.Location = new Point(22, 19);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Size = new Size(79, 15);
            lblMaKH.TabIndex = 8;
            lblMaKH.Text = "Mã khóa học:";
            // 
            // lblTenKH
            // 
            lblTenKH.AutoSize = true;
            lblTenKH.Location = new Point(22, 49);
            lblTenKH.Name = "lblTenKH";
            lblTenKH.Size = new Size(81, 15);
            lblTenKH.TabIndex = 7;
            lblTenKH.Text = "Tên khóa học:";
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(22, 79);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(59, 15);
            lblSoTinChi.TabIndex = 6;
            lblSoTinChi.Text = "Số tín chỉ:";
            // 
            // txtMaKH
            // 
            txtMaKH.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMaKH.Location = new Point(118, 16);
            txtMaKH.Margin = new Padding(3, 2, 3, 2);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(298, 23);
            txtMaKH.TabIndex = 0;
            // 
            // txtTenKH
            // 
            txtTenKH.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenKH.Location = new Point(118, 46);
            txtTenKH.Margin = new Padding(3, 2, 3, 2);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(298, 23);
            txtTenKH.TabIndex = 1;
            // 
            // nudSoTinChi
            // 
            nudSoTinChi.Location = new Point(118, 76);
            nudSoTinChi.Margin = new Padding(3, 2, 3, 2);
            nudSoTinChi.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(88, 23);
            nudSoTinChi.TabIndex = 2;
            nudSoTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SeaGreen;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(223, 74);
            btnThem.Margin = new Padding(3, 2, 3, 2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(109, 24);
            btnThem.TabIndex = 3;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDanhSach.Location = new Point(22, 112);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(136, 17);
            lblDanhSach.TabIndex = 5;
            lblDanhSach.Text = "Danh sách khóa học:";
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstKhoaHoc.FormattingEnabled = true;
            lstKhoaHoc.Location = new Point(22, 134);
            lstKhoaHoc.Margin = new Padding(3, 2, 3, 2);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(394, 154);
            lstKhoaHoc.TabIndex = 4;
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(438, 304);
            Controls.Add(lstKhoaHoc);
            Controls.Add(lblDanhSach);
            Controls.Add(btnThem);
            Controls.Add(nudSoTinChi);
            Controls.Add(txtTenKH);
            Controls.Add(txtMaKH);
            Controls.Add(lblSoTinChi);
            Controls.Add(lblTenKH);
            Controls.Add(lblMaKH);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormQuanLyKhoaHoc";
            Text = "Quản lý Khóa học";
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaKH;
        private Label lblTenKH;
        private Label lblSoTinChi;
        private TextBox txtMaKH;
        private TextBox txtTenKH;
        private NumericUpDown nudSoTinChi;
        private Button btnThem;
        private Label lblDanhSach;
        private ListBox lstKhoaHoc;
    }
}