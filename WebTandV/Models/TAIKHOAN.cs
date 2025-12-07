using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebTandV.Models
{
    public class TAIKHOAN
    {
        [Key]
        public int MaTK { get; set; }

        [Required]
        [StringLength(100)]
        public string TaiKhoan { get; set; }

        [Required]
        [StringLength(100)]
        public string MatKhau { get; set; }

        // 1 = Ứng viên, 2 = Công ty
        public int LoaiTK { get; set; }

        // liên kết với ứng viên
        public int? MaUngVien { get; set; }

        // liên kết với công ty
        public int? MaCongTy { get; set; }
    }
}