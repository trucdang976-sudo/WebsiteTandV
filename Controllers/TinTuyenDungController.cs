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
        private const string SessionViecLamKey = "ViecLamList";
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

        // ==========================================
        // NHÀ TUYỂN DỤNG XEM ĐƠN ỨNG TUYỂN
        // ==========================================
        [Authorize(Roles = "NhaTuyenDung")]
        public ActionResult DonUngTuyen()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int maCT = (int)Session["UserId"];

            var list = db.NOPHOSO
                .Include("UNGVIEN")
                .Include("VIECLAM")
                .Where(x => x.VIECLAM.MaCT == maCT)
                .OrderByDescending(x => x.NgayNop)
                .ToList();

            return View(list);
        }
        private List<VIECLAM> GetViecLamList()
    {
        var list = Session[SessionViecLamKey] as List<VIECLAM>;
        if (list == null)
        {
            list = new List<VIECLAM>();
            Session[SessionViecLamKey] = list;
        }
        return list;
    }
        // GET: DangTin
        public ActionResult DangTin()
        {
            // Kiểm tra role
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "NhaTuyenDung")
            {
                TempData["ErrorMessage"] = "Bạn phải đăng nhập bằng tài khoản Nhà tuyển dụng.";
                return RedirectToAction("Index", "Home");
            }

            // Lấy danh sách ngành nghề
            ViewBag.ChuDeList = db.NGANHNGHEs
                                  .Select(c => new SelectListItem
                                  {
                                      Value = c.MaChuDe.ToString(),
                                      Text = c.TenChuDe
                                  }).ToList();

            return View(new VIECLAM());
        }

        // POST: DangTin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangTin(VIECLAM model)
        {
            // Kiểm tra role
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "NhaTuyenDung")
            {
                TempData["ErrorMessage"] = "Bạn phải đăng nhập bằng tài khoản Nhà tuyển dụng.";
                return RedirectToAction("Index", "Home");
            }

            // Kiểm tra session UserId
            if (Session["UserId"] == null)
            {
                TempData["ErrorMessage"] = "Bạn phải đăng nhập trước khi đăng tin.";
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.ChuDeList = db.NGANHNGHEs
                                      .Select(c => new SelectListItem
                                      {
                                          Value = c.MaChuDe.ToString(),
                                          Text = c.TenChuDe
                                      }).ToList();
                return View(model);
            }

            // Gán MaCT từ session an toàn
            model.MaCT = Convert.ToInt32(Session["UserId"]);
            model.NgayDang = DateTime.Now;

            db.VIECLAMs.Add(model);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Đăng tin thành công!";
            return RedirectToAction("LichSuDangTin");
        }

        // GET: Lịch sử đăng tin
        public ActionResult LichSuDangTin()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "NhaTuyenDung")
            {
                TempData["ErrorMessage"] = "Bạn phải đăng nhập bằng tài khoản Nhà tuyển dụng.";
                return RedirectToAction("Index", "Home");
            }

            int maCT = (int)Session["UserId"];

            var list = db.VIECLAMs
                         .Include("CHUDE")
                         .Where(v => v.MaCT == maCT)
                         .OrderByDescending(v => v.NgayDang)
                         .ToList();

            return View(list);
        }

    }
}