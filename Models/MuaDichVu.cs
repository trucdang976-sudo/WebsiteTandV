using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebTandV.Models
{
    public class MuaDichVu
    {
        public int Id { get; set; }              // Khóa chính
        public int MaDichVu { get; set; }        // Khóa ngoại đến DICHVU
        public string TenGoi { get; set; }       // Tên dịch vụ
        public decimal Gia { get; set; }         // Giá đã mua
        public DateTime NgayMua { get; set; }    // Ngày mua
        public string HinhThucThanhToan { get; set; }  // QR, Bank, v.v.
        public string UserEmail { get; set; }
    }
}