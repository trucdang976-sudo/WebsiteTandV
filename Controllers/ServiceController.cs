using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Controllers
{
    public class ServiceController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        // GET: /Service/Index
        public ActionResult Index()
        {
            // Lấy danh sách gói dịch vụ từ DB hoặc tạo thủ công nếu chưa có
            var services = db.DICHVUs.ToList();
            if (!services.Any())
            {
                services = new List<DICHVU>
                {
                    new DICHVU { MaDichVu = 1, TenGoi = "Cơ bản", GiaUngVien = 50000, GiaNhaTuyenDung = 50000, MoTa = "Trải nghiệm website dài lâu hơn" },
                    new DICHVU { MaDichVu = 2, TenGoi = "Nâng cao", GiaUngVien = 75000, GiaNhaTuyenDung = 100000, MoTa = "Trải nghiệm website nâng cao" },
                    new DICHVU { MaDichVu = 3, TenGoi = "Cao cấp", GiaUngVien = 100000, GiaNhaTuyenDung = 200000, MoTa = "Trải nghiệm gói website cao cấp nhất" },
                };
            }

            return View(services);
        }

        // GET: Service/Buy/1
        public ActionResult Buy(int id)
        {
            var service = db.DICHVUs.Find(id);
            if (service == null) return RedirectToAction("Index");

            // Xác định giá theo role
            var username = User.Identity.Name;
            var role = Session["UserRole"] as string ?? "UngVien"; // lấy role từ session hoặc mặc định
            ViewBag.Price = role == "NhaTuyenDung" ? service.GiaNhaTuyenDung : service.GiaUngVien;

            return View(service);
        }

        // POST: Service/Buy/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Buy(int id, string paymentMethod, string UserBank = null, string UserAccount = null, decimal? Amount = null)
        {
            var service = db.DICHVUs.Find(id);
            if (service == null)
                return HttpNotFound();

            var username = User.Identity.Name;

            // Cập nhật dịch vụ cho người dùng
            var ungVien = db.UNGVIENs.FirstOrDefault(u => u.Email == username);
            if (ungVien != null)
            {
                ungVien.DichVu = service.TenGoi;
                db.SaveChanges();
            }
            else
            {
                var company = db.CONGTYs.FirstOrDefault(c => c.Email == username);
                if (company != null)
                {
                    company.DichVu = service.TenGoi;
                    db.SaveChanges();
                }
            }

            // Ghi nhận thanh toán (giả lập)
            var paymentInfo = $"Hình thức: {paymentMethod}";
            if (paymentMethod == "Bank")
            {
                paymentInfo += $", Ngân hàng: {UserBank}, Số TK: {UserAccount}, Số tiền: {Amount?.ToString("N0")} VNĐ";
            }

            TempData["SuccessMessage"] = $"Bạn đã mua thành công gói: {service.TenGoi}! ({paymentInfo})";

            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}