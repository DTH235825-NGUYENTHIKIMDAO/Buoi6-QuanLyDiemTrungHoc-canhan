namespace QuanLyDiemTrungHoc.Forms
{
    partial class frmDangNhap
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
            pictureBox1 = new PictureBox();
            btnDangNhap = new Button();
            btnHuyBo = new Button();
            label1 = new Label();
            lblStatusUser = new Label();
            label3 = new Label();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.f32bd77c_faa8_4592_a40b_360317e2000b1;
            pictureBox1.Location = new Point(75, 126);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(193, 218);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDangNhap.Location = new Point(368, 382);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(107, 29);
            btnDangNhap.TabIndex = 1;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuyBo.Location = new Point(615, 382);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(107, 29);
            btnHuyBo.TabIndex = 2;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(464, 61);
            label1.Name = "label1";
            label1.Size = new Size(196, 35);
            label1.TabIndex = 3;
            label1.Text = "ĐĂNG NHẬP";
            // 
            // lblStatusUser
            // 
            lblStatusUser.AutoSize = true;
            lblStatusUser.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusUser.Location = new Point(368, 141);
            lblStatusUser.Name = "lblStatusUser";
            lblStatusUser.Size = new Size(130, 22);
            lblStatusUser.TabIndex = 4;
            lblStatusUser.Text = "Tên đăng nhập:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(368, 255);
            label3.Name = "label3";
            label3.Size = new Size(88, 22);
            label3.TabIndex = 5;
            label3.Text = "Mật khẩu:";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(386, 186);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(336, 27);
            txtTenDangNhap.TabIndex = 6;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(386, 317);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(336, 27);
            txtMatKhau.TabIndex = 7;
            txtMatKhau.KeyDown += txtMatKhau_KeyDown;
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(label3);
            Controls.Add(lblStatusUser);
            Controls.Add(label1);
            Controls.Add(btnHuyBo);
            Controls.Add(btnDangNhap);
            Controls.Add(pictureBox1);
            Name = "frmDangNhap";
            Text = "Đăng nhập";
            Load += frmDangNhap_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnDangNhap;
        private Button btnHuyBo;
        private Label label1;
        private Label lblStatusUser;
        private Label label3;
        public TextBox txtTenDangNhap;
        public TextBox txtMatKhau;
    }
}