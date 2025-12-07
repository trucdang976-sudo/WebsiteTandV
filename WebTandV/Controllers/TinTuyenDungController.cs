using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Controllers
{
    public class TinTuyenDungController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();
        // GET: TinTuyenDung
        public ActionResult Index(string location, string salary, string exp)
        {
            var jobs = db.VIECLAMs
                .Include("CONGTY")
                .Include("CHUDE")
                .AsQueryable();

            // =========================
            // 1. LỌC THEO ĐỊA ĐIỂM
            // =========================
            if (!string.IsNullOrEmpty(location))
            {
                jobs = jobs.Where(j => j.DiaDiem.Contains(location));
            }

            // =========================
            // 2. LỌC THEO LƯƠNG (string)
            // Lương trong DB dạng: "10 - 15 triệu"
            // Ta chỉ cần check keyword
            // =========================
            if (!string.IsNullOrEmpty(salary))
            {
                switch (salary)
                {
                    case "5-10":
                        jobs = jobs.Where(j => j.Luong.Contains("5") || j.Luong.Contains("10"));
                        break;

                    case "10-20":
                        jobs = jobs.Where(j => j.Luong.Contains("10") || j.Luong.Contains("20"));
                        break;

                    case "20-30":
                        jobs = jobs.Where(j => j.Luong.Contains("20") || j.Luong.Contains("30"));
                        break;

                    case "30-40":
                        jobs = jobs.Where(j => j.Luong.Contains("30") || j.Luong.Contains("40"));
                        break;

                    case "40-50":
                        jobs = jobs.Where(j => j.Luong.Contains("40") || j.Luong.Contains("50"));
                        break;

                    case "50plus":
                        jobs = jobs.Where(j => j.Luong.Contains("50"));
                        break;
                }
            }

            // =========================
            // 3. LỌC THEO KINH NGHIỆM (YeuCau)
            // =========================
            if (!string.IsNullOrEmpty(exp))
            {
                switch (exp)
                {
                    case "1year":
                        jobs = jobs.Where(j => j.YeuCau.Contains("1 năm") || j.YeuCau.Contains("1 năm kinh nghiệm"));
                        break;

                    case "2year":
                        jobs = jobs.Where(j => j.YeuCau.Contains("2 năm"));
                        break;

                    case "2plus":
                        jobs = jobs.Where(j => j.YeuCau.Contains("trên 2") || j.YeuCau.Contains("3 năm") || j.YeuCau.Contains("4 năm"));
                        break;

                    case "nokn":
                        jobs = jobs.Where(j => j.YeuCau.Contains("không yêu cầu") || j.YeuCau.Contains("Không yêu cầu"));
                        break;

                    case "other":
                        jobs = jobs.Where(j =>
                            !j.YeuCau.Contains("1 năm") &&
                            !j.YeuCau.Contains("2 năm") &&
                            !j.YeuCau.Contains("trên 2") &&
                            !j.YeuCau.Contains("không yêu cầu")
                        );
                        break;
                }
            }

            // giữ trạng thái filter
            ViewBag.SelectedLocation = location;
            ViewBag.SelectedSalary = salary;
            ViewBag.SelectedExp = exp;

            return View(jobs.ToList());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}