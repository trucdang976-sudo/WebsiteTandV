using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebTandV.Models
{
    public class UngTuyen
    {
        public int Id { get; set; }

        public int UngVienId { get; set; }
        public int TinTuyenDungId { get; set; }

        public DateTime NgayUngTuyen { get; set; } = DateTime.Now;

        public string TrangThai { get; set; } = TrangThaiEnum.DangDuyet;

        public virtual UNGVIEN UngVien { get; set; }
        public virtual VIECLAM TinTuyenDung { get; set; }
    }
    public static class TrangThaiEnum
    {
        public const string DangDuyet = "Đang duyệt";
        public const string ThongQua = "Thông qua";
        public const string TuChoi = "Từ chối";
    }
}