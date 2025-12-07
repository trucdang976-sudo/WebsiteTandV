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

        // Biến tĩnh lưu số lượt truy cập
        private static int visitCount = 0;
        private static DateTime? lastAccessTime = null;

        public ActionResult Index(
            int newJobsPage = 1,
            int hotJobsPage = 1,
            int allJobsPage = 1,
            int hotCompaniesPage = 1,
            int newsPage = 1)
        {
            const int pageSize = 6;

            // Tăng lượt truy cập mỗi lần vào trang
            visitCount++;
            lastAccessTime = DateTime.Now;

            // Truyền dữ liệu truy cập vào ViewBag
            ViewBag.VisitCount = visitCount;
            ViewBag.LastAccessTime = lastAccessTime;

            // Tin tuyển dụng mới nhất - phân trang
            var newJobsQuery = db.VIECLAMs.OrderByDescending(v => v.NgayDang);
            int newJobsTotal = newJobsQuery.Count();
            var newJobs = newJobsQuery.Skip((newJobsPage - 1) * pageSize).Take(pageSize).ToList();

            // Tin tuyển dụng HOT - giả sử bảng có cột IsHot kiểu bool (nếu không có, fallback lấy việc làm mới nhất)
            var hotJobsQuery = db.VIECLAMs.Where(j => j.IsHot).OrderByDescending(v => v.NgayDang);
            if (!hotJobsQuery.Any())
            {
                hotJobsQuery = newJobsQuery; // fallback
            }
            int hotJobsTotal = hotJobsQuery.Count();
            var hotJobs = hotJobsQuery.Skip((hotJobsPage - 1) * pageSize).Take(pageSize).ToList();

            // Danh sách việc làm (AllJobs)
            var allJobsQuery = db.VIECLAMs.OrderByDescending(v => v.NgayDang);
            int allJobsTotal = allJobsQuery.Count();
            var allJobs = allJobsQuery.Skip((allJobsPage - 1) * pageSize).Take(pageSize).ToList();

            // Công ty hot - giả sử có cột LuotXem (lượt xem) dùng để đánh giá "hot"
            var hotCompaniesQuery = db.CONGTYs.OrderByDescending(c => c.LuotXem);
            int hotCompaniesTotal = hotCompaniesQuery.Count();
            var hotCompanies = hotCompaniesQuery.Skip((hotCompaniesPage - 1) * pageSize).Take(pageSize).ToList();

            // Tin tức - lấy mới nhất
            var newsQuery = db.TINTUCs.OrderByDescending(t => t.NgayDang);
            int newsTotal = newsQuery.Count();
            var news = newsQuery.Skip((newsPage - 1) * pageSize).Take(pageSize).ToList();

            // Tạo model truyền xuống View
            var model = new HomeViewModel
            {
                NewJobs = newJobs,
                HotJobs = hotJobs,
                AllJobs = allJobs,
                HotCompanies = hotCompanies,
                TinTucs = news
            };

            // Truyền dữ liệu phân trang từng phần vào ViewBag
            ViewBag.NewJobsCurrentPage = newJobsPage;
            ViewBag.NewJobsTotalPages = (int)Math.Ceiling((double)newJobsTotal / pageSize);

            ViewBag.HotJobsCurrentPage = hotJobsPage;
            ViewBag.HotJobsTotalPages = (int)Math.Ceiling((double)hotJobsTotal / pageSize);

            ViewBag.AllJobsCurrentPage = allJobsPage;
            ViewBag.AllJobsTotalPages = (int)Math.Ceiling((double)allJobsTotal / pageSize);

            ViewBag.HotCompaniesCurrentPage = hotCompaniesPage;
            ViewBag.HotCompaniesTotalPages = (int)Math.Ceiling((double)hotCompaniesTotal / pageSize);

            ViewBag.NewsCurrentPage = newsPage;
            ViewBag.NewsTotalPages = (int)Math.Ceiling((double)newsTotal / pageSize);

            return View(model);
        }

        public ActionResult DataAccess()
        {
            ViewBag.VisitCount = visitCount;  // Hoặc lấy dữ liệu thực từ DB nếu có
            ViewBag.LastAccessTime = lastAccessTime;
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}