using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab03_24800600640_lekhanhatnguyen
{
    public partial class FormChinh : Form
    {
        private const string TieuDeGoc = "Hệ Thống Quản Lý — HUTECH";

        public FormChinh()
        {
            InitializeComponent();
        }

        // 2. Hàm mở Form con dùng chung — chống mở trùng
        private void MoFormCon<T>() where T : Form, new()
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f is T)
                {
                    f.Activate();
                    return;
                }
            }

            T formMoi = new T();
            formMoi.MdiParent = this;
            formMoi.Show();
        }

        private void mnuQuanLySinhVien_Click(object sender, EventArgs e)
        {
            MoFormCon<FormQuanLySinhVien>();
        }

        private void mnuQuanLyKhoaHoc_Click(object sender, EventArgs e)
        {
            MoFormCon<FormQuanLyKhoaHoc>();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 3. Hàm sắp xếp cửa sổ dùng chung
        private void SapXepCuaSo(MdiLayout kieuSapXep)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("Chưa có cửa sổ nào để sắp xếp!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            this.LayoutMdi(kieuSapXep);
        }

        private void mnuSapXepTang_Click(object sender, EventArgs e)
        {
            SapXepCuaSo(MdiLayout.Cascade);
        }

        private void mnuSapXepNgang_Click(object sender, EventArgs e)
        {
            SapXepCuaSo(MdiLayout.TileHorizontal);
        }

        private void mnuSapXepDoc_Click(object sender, EventArgs e)
        {
            SapXepCuaSo(MdiLayout.TileVertical);
        }

        // 5. Đóng tất cả Form con
        private void mnuDongTatCa_Click(object sender, EventArgs e)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show("Chưa có cửa sổ nào đang mở!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc muốn đóng tất cả các cửa sổ con đang mở?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rs == DialogResult.Yes)
            {
                foreach (Form f in this.MdiChildren)
                {
                    f.Close();
                }
            }
        }

        // 6. Cập nhật tiêu đề Form cha theo Form con đang active
        private void FormChinh_MdiChildActivate(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.Text = $"{TieuDeGoc} | Đang xem: {this.ActiveMdiChild.Text}";
            }
            else
            {
                this.Text = TieuDeGoc;
            }
        }

        // 7. Xác nhận trước khi thoát nếu còn Form con đang mở
        private void FormChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.MdiChildren.Length > 0)
            {
                DialogResult rs = MessageBox.Show(
                    "Vẫn còn cửa sổ con đang mở. Bạn có chắc muốn thoát ứng dụng?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
