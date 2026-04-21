using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTrungHoc.Data
{
    [Table("Diem")]
    public class Diem
    {
        [Key]
        public int DiemID { get; set; }

        public int HocSinhID { get; set; }
        public int MonHocID { get; set; } // Phải đúng từng chữ hoa/thường
        public int LoaiDiemID { get; set; }
        public int HocKyID { get; set; }

        public double DiemSo { get; set; } // SQL là FLOAT nên dùng double là chuẩn
        public DateTime? NgayNhap { get; set; }

        // CỰC KỲ QUAN TRỌNG: Thêm các thẻ ForeignKey này để dứt điểm lỗi ID1
        [ForeignKey("HocSinhID")]
        public virtual HocSinh HocSinh { get; set; }

        [ForeignKey("MonHocID")]
        public virtual MonHoc MonHoc { get; set; }

        [ForeignKey("LoaiDiemID")]
        public virtual LoaiDiem LoaiDiem { get; set; }

        [ForeignKey("HocKyID")]
        public virtual HocKy HocKy { get; set; }
    }
}
