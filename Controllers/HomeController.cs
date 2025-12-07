using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Controllers
{
    public class HomeController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        

        // Lấy thông tin user trước mỗi action
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            if (User.Identity.IsAuthenticated)
            {
                var userEmail = User.Identity.Name;

                // Kiểm tra ứng viên
                var ungVien = db.UNGVIENs.FirstOrDefault(u => u.Email == userEmail);
                if (ungVien != null)
                {
                    ViewBag.UserRole = "UngVien";
                    ViewBag.UserName = ungVien.HoTen;
                    ViewBag.UserEmail = ungVien.Email;
                    ViewBag.UserSDT = ungVien.SDT;
                    ViewBag.UserDiaChi = ungVien.DiaChi;
                    ViewBag.UserNgaySinh = ungVien.NgaySinh;
                    ViewBag.UserGioiTinh = ungVien.GioiTinh;
                    ViewBag.UserCV = ungVien.CV;
                }
                else
                {
                    // Kiểm tra công ty / nhà tuyển dụng
                    var congTy = db.CONGTYs.FirstOrDefault(c => c.Email == userEmail);
                    if (congTy != null)
                    {
                        ViewBag.UserRole = "NhaTuyenDung";
                        ViewBag.UserName = congTy.TenCT; // Hoặc TenCT nếu muốn hiển thị tên công ty
                        ViewBag.UserEmail = congTy.Email;
                        ViewBag.UserSDT = congTy.SDT;
                        ViewBag.UserDiaChi = congTy.DiaChi;
                        ViewBag.UserLogo = congTy.Logo;
                        ViewBag.UserMoTa = congTy.MoTa;
                        ViewBag.UserWebsite = congTy.Website;
                    }
                }
            }
        }

        public ActionResult Index(
    int newJobsPage = 1,
    int hotJobsPage = 1,
    int allJobsPage = 1,
    int hotCompaniesPage = 1,
    int newsPage = 1)
        {
            const int pageSize = 6;

            // Lưu truy cập
            var log = new VisitLog
            {
                AccessTime = DateTime.Now,
                IPAddress = Request.UserHostAddress,
                UserAgent = Request.UserAgent
            };
            db.VisitLogs.Add(log);
            db.SaveChanges();

            // Lấy tổng truy cập từ database
            ViewBag.VisitCount = db.VisitLogs.Count();
            ViewBag.LastAccessTime = db.VisitLogs.OrderByDescending(v => v.AccessTime)
                                                .Select(v => v.AccessTime)
                                                .FirstOrDefault();

            // Việc làm mới nhất
            var newJobsQuery = db.VIECLAMs.OrderByDescending(v => v.NgayDang);
            var newJobs = newJobsQuery.Skip((newJobsPage - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.NewJobsCurrentPage = newJobsPage;
            ViewBag.NewJobsTotalPages = (int)Math.Ceiling((double)newJobsQuery.Count() / pageSize);

            // Việc làm HOT
            var hotJobsQuery = db.VIECLAMs.Where(j => j.IsHot).OrderByDescending(v => v.NgayDang);
            if (!hotJobsQuery.Any()) hotJobsQuery = newJobsQuery; // fallback
            var hotJobs = hotJobsQuery.Skip((hotJobsPage - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.HotJobsCurrentPage = hotJobsPage;
            ViewBag.HotJobsTotalPages = (int)Math.Ceiling((double)hotJobsQuery.Count() / pageSize);

            // Tất cả việc làm
            var allJobsQuery = db.VIECLAMs.OrderByDescending(v => v.NgayDang);
            var allJobs = allJobsQuery.Skip((allJobsPage - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.AllJobsCurrentPage = allJobsPage;
            ViewBag.AllJobsTotalPages = (int)Math.Ceiling((double)allJobsQuery.Count() / pageSize);

            // Công ty HOT
            var hotCompaniesQuery = db.CONGTYs.OrderByDescending(c => c.LuotXem);
            var hotCompanies = hotCompaniesQuery.Skip((hotCompaniesPage - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.HotCompaniesCurrentPage = hotCompaniesPage;
            ViewBag.HotCompaniesTotalPages = (int)Math.Ceiling((double)hotCompaniesQuery.Count() / pageSize);

            // Tin tức
            var newsQuery = db.TINTUCs.OrderByDescending(t => t.NgayDang);
            var news = newsQuery.Skip((newsPage - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.NewsCurrentPage = newsPage;
            ViewBag.NewsTotalPages = (int)Math.Ceiling((double)newsQuery.Count() / pageSize);

            var model = new HomeViewModel
            {
                NewJobs = newJobs,
                HotJobs = hotJobs,
                AllJobs = allJobs,
                HotCompanies = hotCompanies,
                TinTucs = news
            };

            return View(model);
        }

        public ActionResult DataAccess()
        {
            ViewBag.VisitCount = db.VisitLogs.Count();
            ViewBag.LastAccessTime = db.VisitLogs.OrderByDescending(v => v.AccessTime).Select(v => v.AccessTime).FirstOrDefault();
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}