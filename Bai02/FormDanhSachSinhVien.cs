using Bai02;
using System.ComponentModel;

namespace Bai02
{
    public partial class FormDanhSachSinhVien : Form
    {
        private List<SinhVien> danhSachSV = new List<SinhVien>();

        public FormDanhSachSinhVien()
        {
            InitializeComponent();
        }

        private void FormDanhSachSinhVien_Load(object sender, EventArgs e)
        {
            danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
            danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
            danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cương", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình", DiemTB = null });

            CapNhatLuoi();
        }

        private void CapNhatLuoi()
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = new BindingList<SinhVien>(danhSachSV);

            dgvSinhVien.Columns["MaSV"]!.HeaderText = "Mã SV";
            dgvSinhVien.Columns["HoTen"]!.HeaderText = "Họ và Tên";
            dgvSinhVien.Columns["NgaySinh"]!.HeaderText = "Ngày sinh";
            dgvSinhVien.Columns["NgaySinh"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvSinhVien.Columns["GioiTinh"]!.HeaderText = "Giới tính";
            dgvSinhVien.Columns["Khoa"]!.HeaderText = "Khoa";
            dgvSinhVien.Columns["DiemTB"]!.HeaderText = "Điểm TB";

            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";
            dgvSinhVien.ClearSelection();
        }

        // 6. Hiển thị "Chưa có" khi DiemTB == null
        private void dgvSinhVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSinhVien.Columns[e.ColumnIndex].Name == "DiemTB" && e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
        }

        // Thêm mới qua Form con (ShowDialog)
        private void btnThem_Click(object sender, EventArgs e)
        {
            List<string> dsMaHienCo = danhSachSV.Select(sv => sv.MaSV).ToList();

            using (FormChiTietSinhVien frm = new FormChiTietSinhVien(null, dsMaHienCo))
            {
                if (frm.ShowDialog() == DialogResult.OK && frm.KetQua != null)
                {
                    danhSachSV.Add(frm.KetQua);
                    CapNhatLuoi();
                }
            }
        }

        // Sửa qua Form con (ShowDialog)
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvSinhVien.SelectedRows[0].DataBoundItem is SinhVien svDangChon)
            {
                List<string> dsMaHienCo = danhSachSV.Select(sv => sv.MaSV).ToList();

                using (FormChiTietSinhVien frm = new FormChiTietSinhVien(svDangChon, dsMaHienCo))
                {
                    if (frm.ShowDialog() == DialogResult.OK && frm.KetQua != null)
                    {
                        svDangChon.HoTen = frm.KetQua.HoTen;
                        svDangChon.NgaySinh = frm.KetQua.NgaySinh;
                        svDangChon.GioiTinh = frm.KetQua.GioiTinh;
                        svDangChon.Khoa = frm.KetQua.Khoa;
                        svDangChon.DiemTB = frm.KetQua.DiemTB;
                        CapNhatLuoi();
                    }
                }
            }
        }

        // 5. Xác nhận trước khi xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvSinhVien.SelectedRows[0].DataBoundItem is SinhVien svDangChon)
            {
                DialogResult rs = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa sinh viên \"{svDangChon.HoTen}\" không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs == DialogResult.Yes)
                {
                    danhSachSV.Remove(svDangChon);
                    CapNhatLuoi();
                }
            }
        }
    }
}