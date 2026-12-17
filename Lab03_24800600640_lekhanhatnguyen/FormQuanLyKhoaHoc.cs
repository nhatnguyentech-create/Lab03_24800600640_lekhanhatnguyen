using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Lab03_24800600640_lekhanhatnguyen
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaKH.Text.Trim();
            string ten = txtTenKH.Text.Trim();

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên khóa học!", "Thiếu thông tin",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKH.Focus();
                return;
            }

            string thongTin = $"{ma} - {ten} ({nudSoTinChi.Value} tín chỉ)";
            lstKhoaHoc.Items.Add(thongTin);

            txtMaKH.Clear();
            txtTenKH.Clear();
            nudSoTinChi.Value = 1;
            txtMaKH.Focus();
        }
    }
}