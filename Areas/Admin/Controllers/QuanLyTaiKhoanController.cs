using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Areas.Admin.Controllers
{
    public class QuanLyTaiKhoanController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        private bool IsAdminLoggedIn()
        {
            return Session["AdminId"] != null;
        }
        // =========================
        // DANH SÁCH ỨNG VIÊN
        // =========================
        public ActionResult DanhSachUngVien()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            var ungVien = db.TAIKHOANs
                .Where(u => u.LoaiTK == 1)
                .OrderBy(u => u.TaiKhoan1)
                .ToList();

            // Kiểm tra dữ liệu
            foreach (var uv in ungVien)
            {
                System.Diagnostics.Debug.WriteLine($"Tài khoản: {uv.TaiKhoan1}, Email: {uv.Email}");
            }

            return View(ungVien);
        }

        // =========================
        // DANH SÁCH NHÀ TUYỂN DỤNG
        // =========================
        public ActionResult DanhSachNhaTuyenDung()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            var nhaTuyenDung = db.TAIKHOANs
                .Where(u => u.LoaiTK == 2)
                .OrderBy(u => u.TaiKhoan1)
                .ToList();

            // Debug: kiểm tra dữ liệu
            foreach (var nd in nhaTuyenDung)
            {
                System.Diagnostics.Debug.WriteLine($"Tài khoản: {nd.TaiKhoan1}, Email: {nd.Email}");
            }

            return View(nhaTuyenDung);
        }

        // =========================
        // XÓA TÀI KHOẢN
        // =========================
        public ActionResult Xoa(int id, int loaiTK)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            var user = db.TAIKHOANs.Find(id);
            if (user != null)
            {
                db.TAIKHOANs.Remove(user);
                db.SaveChanges();
            }

            // Quay lại đúng view theo loại tài khoản
            if (loaiTK == 1) return RedirectToAction("DanhSachUngVien");
            if (loaiTK == 2) return RedirectToAction("DanhSachNhaTuyenDung");

            return RedirectToAction("DanhSachUngVien"); // Mặc định
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}