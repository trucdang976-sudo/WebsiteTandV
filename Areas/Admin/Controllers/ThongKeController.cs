using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Areas.Admin.Controllers
{
    public class ThongKeController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        public ActionResult Index()
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            ViewBag.TotalUsers = db.TAIKHOANs.Count();
            ViewBag.TotalJobs = db.VIECLAMs.Count();
            ViewBag.TotalCompanies = db.CONGTYs.Count();
            return View();
        }

        public ActionResult TruyCap()
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            var logs = db.VisitLogs.OrderByDescending(v => v.AccessTime).ToList();
            return View(logs);
        }

        public ActionResult DanhGia()
        {
            if (Session["AdminId"] == null) return RedirectToAction("Login", "Home");
            var reviews = db.Reviews.OrderByDescending(r => r.CreatedAt).ToList();
            return View(reviews);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}