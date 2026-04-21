using QuanLyDiemTrungHoc.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDiemTrungHoc.Forms
{
    public partial class frmDoiMatKhau : Form
    {
        // Khởi tạo database
        QLDTHDbContext db = new QLDTHDbContext();

        // Biến lưu tên đăng nhập đang dùng (truyền từ Form chính sang)
        public string TenDangNhapDangDung { get; set; }
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra không được để trống
            if (string.IsNullOrWhiteSpace(txtMatKhauCu.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhauMoi.Text) ||
                string.IsNullOrWhiteSpace(txtXacNhanMK.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tất cả các ô!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra mật khẩu mới và xác nhận có khớp không
            if (txtMatKhauMoi.Text != txtXacNhanMK.Text)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp nhau!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 1. Sửa 'tenUser' thành 'TenDangNhap' cho khớp với file DangNhap.cs
                var taiKhoan = db.DangNhaps.FirstOrDefault(x => x.TenDangNhap == TenDangNhapDangDung);

                if (taiKhoan != null)
                {
                    // 2. Sửa '.Password' thành '.MatKhau' cho khớp với file DangNhap.cs
                    if (taiKhoan.MatKhau != txtMatKhauCu.Text)
                    {
                        MessageBox.Show("Mật khẩu cũ không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 3. Cập nhật mật khẩu mới vào thuộc tính MatKhau
                    taiKhoan.MatKhau = txtMatKhauMoi.Text;
                    db.SaveChanges();

                    MessageBox.Show("Đổi mật khẩu thành công!", "Chúc mừng");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }   

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
