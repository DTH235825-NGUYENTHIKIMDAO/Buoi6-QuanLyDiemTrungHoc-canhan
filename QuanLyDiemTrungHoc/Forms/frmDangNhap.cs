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
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenDangNhap.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtMatKhau.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");
                txtMatKhau.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

      //  private void btnHuyBo_Click(object sender, EventArgs e)

       //{
         //    Application.Exit();
      //  }


        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // 1. Đặt tiêu chuẩn ẩn mật khẩu của hệ thống (hiện dấu chấm tròn đen)
            txtMatKhau.UseSystemPasswordChar = true;

            // Hoặc nếu muốn hiện dấu sao '*' thì dùng dòng này thay thế:
            // txtMatKhau.PasswordChar = '*';

           
            txtTenDangNhap.Focus();
        }


        private void btnHuyBo_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }
    }
}
