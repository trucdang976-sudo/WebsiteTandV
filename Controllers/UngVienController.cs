using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Controllers
{
    public class UngVienController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        [Authorize(Roles = "UngVien")]
        public ActionResult Index()
        {
            int id = (int)Session["UserId"];

            var list = db.UngTuyens
                .Where(x => x.UngVienId == id)
                .OrderByDescending(x => x.NgayUngTuyen)
                .ToList();

            return View(list);
        }

        public ActionResult ViecLamDaUngTuyen()
        {
            int id = (int)Session["UserId"];

            var list = db.UngTuyens
                .Where(x => x.UngVienId == id)
                .ToList();

            return View(list);
        }

        public ActionResult HoSoUngVien()
        {
            int id = (int)Session["UserId"];

            var model = db.UNGVIENs.FirstOrDefault(x => x.MaUV == id);

            return View(model);
        }

        [HttpPost]
        public ActionResult UngTuyen(int tinId)
        {
            int userId = (int)Session["UserId"];

            // Kiểm tra đã ứng tuyển hay chưa
            var existed = db.UngTuyens
                .FirstOrDefault(x => x.UngVienId == userId && x.TinTuyenDungId == tinId);

            if (existed != null)
            {
                TempData["Error"] = "Bạn đã ứng tuyển tin này rồi!";
                return RedirectToAction("Details", "TinTuyenDung", new { id = tinId });
            }

            // TẠO DỮ LIỆU ỨNG TUYỂN
            var ut = new UngTuyen
            {
                UngVienId = userId,
                TinTuyenDungId = tinId,
                TrangThai = TrangThaiEnum.DangDuyet,                // 0 = Đang duyệt
                NgayUngTuyen = DateTime.Now
            };

            db.UngTuyens.Add(ut);
            db.SaveChanges();

            TempData["Success"] = "Ứng tuyển thành công!";
            return RedirectToAction("Index");   // ĐÚNG
        }

    }
}