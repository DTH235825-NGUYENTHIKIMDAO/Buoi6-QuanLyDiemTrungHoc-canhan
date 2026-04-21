namespace QuanLyDiemTrungHoc.Forms
{
    partial class frmDoiMatKhau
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtMatKhauCu = new TextBox();
            txtMatKhauMoi = new TextBox();
            txtXacNhanMK = new TextBox();
            btnLuu = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F);
            label1.Location = new Point(90, 39);
            label1.Name = "label1";
            label1.Size = new Size(111, 22);
            label1.TabIndex = 0;
            label1.Text = "Mật khẩu cũ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F);
            label2.Location = new Point(90, 116);
            label2.Name = "label2";
            label2.Size = new Size(124, 22);
            label2.TabIndex = 1;
            label2.Text = "Mật khẩu mới:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.Location = new Point(90, 201);
            label3.Name = "label3";
            label3.Size = new Size(199, 22);
            label3.TabIndex = 2;
            label3.Text = "Xác nhận mật khẩu mới:";
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Font = new Font("Times New Roman", 12F);
            txtMatKhauCu.Location = new Point(329, 39);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.Size = new Size(194, 30);
            txtMatKhauCu.TabIndex = 3;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Font = new Font("Times New Roman", 12F);
            txtMatKhauMoi.Location = new Point(329, 116);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(194, 30);
            txtMatKhauMoi.TabIndex = 4;
            // 
            // txtXacNhanMK
            // 
            txtXacNhanMK.Font = new Font("Times New Roman", 12F);
            txtXacNhanMK.Location = new Point(329, 193);
            txtXacNhanMK.Name = "txtXacNhanMK";
            txtXacNhanMK.Size = new Size(194, 30);
            txtXacNhanMK.TabIndex = 5;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = SystemColors.ControlLight;
            btnLuu.Font = new Font("Times New Roman", 12F);
            btnLuu.Location = new Point(137, 265);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(118, 48);
            btnLuu.TabIndex = 6;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = SystemColors.ControlLight;
            btnThoat.Font = new Font("Times New Roman", 12F);
            btnThoat.ForeColor = SystemColors.ActiveCaptionText;
            btnThoat.Location = new Point(394, 265);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(106, 48);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 350);
            Controls.Add(btnThoat);
            Controls.Add(btnLuu);
            Controls.Add(txtXacNhanMK);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(txtMatKhauCu);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmDoiMatKhau";
            Text = "Đổi mật khẩu";
            Load += frmDoiMatKhau_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtMatKhauCu;
        private TextBox txtMatKhauMoi;
        private TextBox txtXacNhanMK;
        private Button btnLuu;
        private Button btnThoat;
    }
}