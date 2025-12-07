using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebTandV.Models;
using System.Data.Entity;

namespace WebTandV.Areas.Admin.Controllers
{
    public class ViecLamController : Controller
    {
        websiteEntities2 db = new websiteEntities2();

        // ===================== INDEX =====================
        public ActionResult Index()
        {
            var list = db.VIECLAM
                         .Include("CONGTY")
                         .Include("CHUDE")
                         .OrderByDescending(v => v.NgayDang)
                         .ToList();

            return View(list);
        }

        // ===================== DETAILS =====================
        public ActionResult Details(int id)
        {
            var vl = db.VIECLAM
                       .Include("CONGTY")
                       .Include("CHUDE")
                       .FirstOrDefault(v => v.MaVL == id);

            if (vl == null)
                return HttpNotFound();

            return View(vl);
        }

        // ===================== CREATE - GET =====================
        public ActionResult Create()
        {
            ViewBag.MaCT = new SelectList(db.CONGTY, "MaCT", "TenCT");
            ViewBag.MaChuDe = new SelectList(db.CHUDE, "MaChuDe", "TenChuDe");

            return View();
        }

        // ===================== CREATE - POST =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VIECLAM vl)
        {
            if (ModelState.IsValid)
            {
                vl.NgayDang = DateTime.Now;

                db.VIECLAM.Add(vl);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.MaCT = new SelectList(db.CONGTY, "MaCT", "TenCT", vl.MaCT);
            ViewBag.MaChuDe = new SelectList(db.CHUDE, "MaChuDe", "TenChuDe", vl.MaChuDe);

            return View(vl);
        }

        // ===================== EDIT - GET =====================
        public ActionResult Edit(int id)
        {
            var vl = db.VIECLAM.Find(id);
            if (vl == null)
                return HttpNotFound();

            ViewBag.MaCT = new SelectList(db.CONGTY, "MaCT", "TenCT", vl.MaCT);
            ViewBag.MaChuDe = new SelectList(db.CHUDE, "MaChuDe", "TenChuDe", vl.MaChuDe);

            return View(vl);
        }

        // ===================== EDIT - POST =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(VIECLAM vl)
        {
            if (ModelState.IsValid)
            {
                db.Entry(vl).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaCT = new SelectList(db.CONGTY, "MaCT", "TenCT", vl.MaCT);
            ViewBag.MaChuDe = new SelectList(db.CHUDE, "MaChuDe", "TenChuDe", vl.MaChuDe);

            return View(vl);
        }

        // ===================== DELETE - GET =====================
        public ActionResult Delete(int id)
        {
            var vl = db.VIECLAM
                       .Include("CONGTY")
                       .Include("CHUDE")
                       .FirstOrDefault(v => v.MaVL == id);

            if (vl == null)
                return HttpNotFound();

            return View(vl);
        }

        // ===================== DELETE - POST =====================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var vl = db.VIECLAM.Find(id);

            if (vl == null)
                return HttpNotFound();

            db.VIECLAM.Remove(vl);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
