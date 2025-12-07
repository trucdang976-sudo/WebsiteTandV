using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Areas.Admin.Controllers
{
    public class QuanLyTinTucController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        // =========================
        // KIỂM TRA ĐĂNG NHẬP ADMIN
        // =========================
        private bool IsAdminLoggedIn()
        {
            return Session["AdminId"] != null;
        }

        // =========================
        // DANH SÁCH TIN TỨC
        // =========================
        public ActionResult DanhSachTinTuc()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            var news = db.TINTUCs.OrderByDescending(t => t.NgayDang).ToList();
            return View(news);
        }

        // =========================
        // THÊM TIN TỨC
        // =========================
        public ActionResult ThemTinTuc()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemTinTuc(TINTUC model, HttpPostedFileBase HinhAnhFile)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            if (ModelState.IsValid)
            {
                model.NgayDang = DateTime.Now;

                // Xử lý upload hình ảnh
                if (HinhAnhFile != null && HinhAnhFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(HinhAnhFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Images/TinTuc"), fileName);
                    HinhAnhFile.SaveAs(path);
                    model.HinhAnh = "/Content/Images/TinTuc/" + fileName;
                }

                db.TINTUCs.Add(model);
                db.SaveChanges();
                return RedirectToAction("DanhSachTinTuc", "QuanLyTinTuc", new { area = "Admin" });
            }
            return View(model);
        }

        // =========================
        // SỬA TIN TỨC
        // =========================
        public ActionResult SuaTinTuc(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            var news = db.TINTUCs.Find(id);
            if (news == null)
                return HttpNotFound();

            return View(news);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaTinTuc(TINTUC model, HttpPostedFileBase HinhAnhFile)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            if (ModelState.IsValid)
            {
                var news = db.TINTUCs.Find(model.MaTin);
                if (news != null)
                {
                    news.TieuDe = model.TieuDe;
                    news.NoiDung = model.NoiDung;
                    news.LinkBaiViet = model.LinkBaiViet;

                    // Upload hình ảnh mới nếu có
                    if (HinhAnhFile != null && HinhAnhFile.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(HinhAnhFile.FileName);
                        var path = Path.Combine(Server.MapPath("~/Content/Images/TinTuc"), fileName);
                        HinhAnhFile.SaveAs(path);
                        news.HinhAnh = "/Content/Images/TinTuc/" + fileName;
                    }

                    db.SaveChanges();
                }
                return RedirectToAction("DanhSachTinTuc", "QuanLyTinTuc", new { area = "Admin" });
            }
            return View(model);
        }

        // =========================
        // XÓA TIN TỨC
        // =========================
        public ActionResult XoaTinTuc(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            var news = db.TINTUCs.Find(id);
            if (news != null)
            {
                // Xóa file hình ảnh nếu tồn tại
                if (!string.IsNullOrEmpty(news.HinhAnh))
                {
                    var filePath = Server.MapPath(news.HinhAnh);
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }

                db.TINTUCs.Remove(news);
                db.SaveChanges();
            }
            return RedirectToAction("DanhSachTinTuc", "QuanLyTinTuc", new { area = "Admin" });
        }

        // =========================
        // GIẢI PHÓNG RESOURCE
        // =========================
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}