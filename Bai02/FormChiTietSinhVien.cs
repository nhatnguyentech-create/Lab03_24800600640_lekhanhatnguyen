using Bai02;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bai02
{
    public partial class FormChiTietSinhVien : Form
    {
        private readonly List<string> _danhSachMaSVHienCo;
        private readonly bool _laCheDoSua;

        // Property trả kết quả về Form cha
        public SinhVien? KetQua { get; private set; }

        // Constructor nhận dữ liệu đầu vào (sv == null là Thêm mới, ngược lại là Sửa)
        public FormChiTietSinhVien(SinhVien? sv, List<string> danhSachMaSVHienCo)
        {
            InitializeComponent();
            _danhSachMaSVHienCo = danhSachMaSVHienCo ?? new List<string>();
            _laCheDoSua = sv != null;

            cboKhoa.Items.AddRange(new string[]
            {
                "Công nghệ thông tin",
                "Quản trị kinh doanh",
                "Kỹ thuật Công trình",
                "Ngôn ngữ Anh",
                "Tài chính - Ngân hàng"
            });
            cboKhoa.SelectedIndex = 0;

            if (_laCheDoSua && sv != null)
            {
                this.Text = "Sửa thông tin sinh viên";
                txtMaSV.Text = sv.MaSV;
                txtMaSV.ReadOnly = true; // Không cho sửa Mã SV
                txtHoTen.Text = sv.HoTen;
                dtpNgaySinh.Value = sv.NgaySinh;
                radNam.Checked = sv.GioiTinh == "Nam";
                radNu.Checked = sv.GioiTinh == "Nữ";
                cboKhoa.SelectedItem = sv.Khoa;
                txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "";
            }
            else
            {
                this.Text = "Thêm sinh viên mới";
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            // 1. Validate Mã SV không trống
            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show("Mã SV không được để trống!", "Thiếu thông tin",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            // 2. Kiểm tra trùng Mã SV khi Thêm mới
            if (!_laCheDoSua && _danhSachMaSVHienCo.Any(m => m.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã SV đã tồn tại trong danh sách!", "Trùng mã",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            // 3. Validate Họ tên không trống
            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Họ và tên không được để trống!", "Thiếu thông tin",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            // 4. Validate Điểm TB (cho phép trống = null, nếu có nhập phải từ 0–10)
            double? diemTB = null;
            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng 0 đến 10!", "Lỗi định dạng",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return;
                }
                diemTB = diem;
            }

            // Gán kết quả và đóng Form với DialogResult.OK
            KetQua = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = radNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.SelectedItem!.ToString()!,
                DiemTB = diemTB
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
