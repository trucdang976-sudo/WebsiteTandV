using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Areas.Admin.Controllers
{
    public class QuanLyDichVuController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        public ActionResult DanhSachDichVu()
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            var services = db.DICHVUs.OrderBy(s => s.TenGoi).ToList();
            return View(services);
        }

        public ActionResult ThemDichVu()
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemDichVu(DICHVU model)
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            if (ModelState.IsValid)
            {
                db.DICHVUs.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult SuaDichVu(int id)
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            var service = db.DICHVUs.Find(id);
            if (service == null) return HttpNotFound();
            return View(service);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaDichVu(DICHVU model)
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            if (ModelState.IsValid)
            {
                var service = db.DICHVUs.Find(model.MaDichVu);
                if (service != null)
                {
                    service.TenGoi = model.TenGoi;
                    service.GiaUngVien = model.GiaUngVien;
                    service.GiaNhaTuyenDung = model.GiaNhaTuyenDung;
                    service.MoTa = model.MoTa;
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult XoaDichVu(int id)
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            var service = db.DICHVUs.Find(id);
            if (service != null)
            {
                db.DICHVUs.Remove(service);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}