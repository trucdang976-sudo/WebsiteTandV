using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebTandV.Models
{
    public class UserModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        // Ứng viên
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string AnhUngVienPath { get; set; }
        public string CvPath { get; set; }
        public string DichVu { get; set; }

        // Nhà tuyển dụng
        public string TenCongTy { get; set; }
        public string TenNguoiDieuHanh { get; set; }
        public string DiaChiTruSo { get; set; }
        public int? SoChiNhanh { get; set; }
        public int? NamBatDau { get; set; }
        public string MaSoThue { get; set; }
        public string AnhNhaTuyenDungPath { get; set; }
        public string FileChungThucPath { get; set; }

        public DateTime? InfoCompletedDate { get; set; }
    }
}