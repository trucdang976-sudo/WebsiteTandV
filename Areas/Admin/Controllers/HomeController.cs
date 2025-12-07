using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        // =========================
        // TRANG LOGIN ADMIN
        // =========================
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ thông tin đăng nhập.";
                return View();
            }

            var admin = db.ADMINs.FirstOrDefault(a => a.UserName == username && a.Password == password);
            if (admin != null)
            {
                Session["AdminId"] = admin.AdminId;
                Session["AdminName"] = admin.UserName;
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }

            ViewBag.ErrorMessage = "Sai tên đăng nhập hoặc mật khẩu.";
            return View();
        }

        // =========================
        // LOGOUT ADMIN
        // =========================
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        // =========================
        // TRANG INDEX ADMIN
        // =========================
        public ActionResult Index()
        {
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            ViewBag.AdminName = Session["AdminName"];

            var model = new AdminDashboardViewModel
            {
                CongTys = db.CONGTYs.OrderBy(c => c.TenCT).ToList(),
                TinTuyenDungs = db.VIECLAMs.OrderByDescending(t => t.NgayDang).ToList()
            };

            return View(model);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}