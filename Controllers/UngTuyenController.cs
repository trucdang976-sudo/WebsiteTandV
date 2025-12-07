using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Controllers
{
    public class UngTuyenController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        [HttpPost]
        public ActionResult Apply(int tinTuyenDungId)
        {
            // Lấy Id ứng viên từ session
            if (Session["UngVienId"] == null)
            {
                // Nếu chưa login, redirect về login
                return RedirectToAction("Login", "UngVien");
            }

            int ungVienId = Convert.ToInt32(Session["UngVienId"]);

            // Kiểm tra đã ứng tuyển chưa
            var existed = db.UngTuyens.Any(u => u.UngVienId == ungVienId && u.TinTuyenDungId == tinTuyenDungId);
            if (!existed)
            {
                var ungTuyen = new UngTuyen
                {
                    UngVienId = ungVienId,
                    TinTuyenDungId = tinTuyenDungId,
                    NgayUngTuyen = DateTime.Now,
                    TrangThai = TrangThaiEnum.DangDuyet
                };
                db.UngTuyens.Add(ungTuyen);
                db.SaveChanges();
            }

            // Quay lại trang Apply hiển thị trạng thái
            return RedirectToAction("Apply", new { tinTuyenDungId = tinTuyenDungId });
        }
    }
}