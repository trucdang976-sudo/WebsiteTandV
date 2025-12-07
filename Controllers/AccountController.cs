using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using WebTandV.Models;

namespace WebTandV.Controllers
{
    public class AccountController : Controller
    {
        private const string SessionUserListKey = "UserList";
        private WebsiteDbContext db = new WebsiteDbContext();
        private List<UserModel> GetUsers()
        {
            var users = Session[SessionUserListKey] as List<UserModel>;
            if (users == null)
            {
                users = new List<UserModel>();
                Session[SessionUserListKey] = users;
            }
            return users;
        }

        // ========================
        //        REGISTER
        // ========================
        [HttpPost]
        public ActionResult Register(string Username, string Email, string Password, string ConfirmPassword, string Role)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(ConfirmPassword) ||
                string.IsNullOrEmpty(Role))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin.";
                return RedirectToAction("Index", "Home");
            }

            if (Password != ConfirmPassword)
            {
                TempData["ErrorMessage"] = "Mật khẩu xác nhận không đúng.";
                return RedirectToAction("Index", "Home");
            }

            var users = GetUsers();

            if (users.Any(u => u.Username.Equals(Username, StringComparison.OrdinalIgnoreCase)))
            {
                TempData["ErrorMessage"] = "Tên đăng nhập đã tồn tại.";
                return RedirectToAction("Index", "Home");
            }

            if (Role == "UngVien")
            {
                var ungVien = new UNGVIEN
                {
                    HoTen = "",
                    Email = Email
                };
                db.UNGVIENs.Add(ungVien);
                db.SaveChanges();
                var tk = new TAIKHOAN
                {
                    TaiKhoan1 = Username,
                    MatKhau = Password,
                    LoaiTK = 1,
                    MaUV = ungVien.MaUV
                };
                db.TAIKHOANs.Add(tk);
            }
            else if (Role == "NhaTuyenDung")
            {
                var congTy = new CONGTY
                {
                    TenCT = "Username",
                    Email = Email
                };
                db.CONGTYs.Add(congTy);
                db.SaveChanges();
                var tk = new TAIKHOAN
                {
                    TaiKhoan1 = Username,
                    MatKhau = Password,
                    LoaiTK = 2,
                    MaCT = congTy.MaCT
                };
                db.TAIKHOANs.Add(tk);
            }
            db.SaveChanges();
            FormsAuthentication.SetAuthCookie(Username, false);
            Session["UserRole"] = Role;
            TempData["SuccessMessage"] = $"Chào mừng {Username}! đã đăng ký thành công!";
            return Role == "UngVien"
                ? RedirectToAction("Index", "ViecLam")
                : RedirectToAction("Index", "Service");
        }

        // ========================
        //         LOGIN
        // ========================
        [HttpPost]
        public ActionResult Login(string Username, string Password)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return RedirectToAction("Index", "Home");
            }
            var user = db.TAIKHOANs.FirstOrDefault(u => u.TaiKhoan1 == Username && u.MatKhau == Password);
            if (user != null)
            {
                FormsAuthentication.SetAuthCookie(Username, false);
                Session["UserRole"] = user.LoaiTK == 1 ? "UngVien" : "NhaTuyenDung";
                TempData["SuccessMessage"] = $"Chào mừng {Username}! đã đăng nhập thành công!";
                return user.LoaiTK == 1 ?
                    RedirectToAction("Index", "ViecLam")
                    : RedirectToAction("Index", "Service");
            }

            TempData["ErrorMessage"] = "Tên đăng nhập hoặc mật khẩu không đúng.";
            return RedirectToAction("Index", "Home");
        }

        // ========================
        //        LOGOUT
        // ========================
        [HttpPost]
        public ActionResult Logout()
        {
            // Lưu username hoặc thông tin cần thiết nếu muốn track
            FormsAuthentication.SignOut();
            Session["UserRole"] = null;

            // Redirect tới trang Review, có thể dùng TempData để lưu trang gốc
            TempData["ReturnUrl"] = Url.Action("Index", "Home");
            return RedirectToAction("Review");
        }

        public ActionResult Review()
        {
            // Lấy Username từ Session
            ViewBag.User = Session["Username"]?.ToString() ?? "Khách";

            // Lưu URL trang trước để redirect lại
            TempData["ReturnUrl"] = Request.UrlReferrer?.ToString();

            return View();
        }

        [HttpPost]
        public ActionResult SubmitReview(int ReviewContent, string Comment, string ReturnUrl)
        {
            // Lấy Username từ SESSION, KHÔNG nhận từ form
            string username = Session["Username"]?.ToString() ?? "Khách";

            Review review = new Review
            {
                Username = username,
                Rating = ReviewContent,
                Comment = Comment,
                CreatedAt = DateTime.Now
            };

            db.Reviews.Add(review);
            db.SaveChanges();

            TempData["Message"] = "Cảm ơn bạn đã gửi đánh giá!";

            // Quay lại trang trước
            if (!string.IsNullOrEmpty(ReturnUrl))
                return Redirect(ReturnUrl);

            return RedirectToAction("Index", "Home");
        }


        // ========================
        //       USER INFO
        // ========================
        public ActionResult UserInfo()
        {
            var username = User.Identity.Name;

            // Lấy tài khoản từ database
            var account = db.TAIKHOANs.FirstOrDefault(u => u.TaiKhoan1 == username);
            if (account == null)
                return RedirectToAction("Index", "Home");

            object model = null;

            if (account.LoaiTK == 1) // UngVien
            {
                model = db.UNGVIENs.FirstOrDefault(u => u.MaUV == account.MaUV);
            }
            else if (account.LoaiTK == 2) // NhaTuyenDung
            {
                model = db.CONGTYs.FirstOrDefault(c => c.MaCT == account.MaCT);
            }

            if (model == null)
                return RedirectToAction("Index", "Home");

            ViewBag.User = User.Identity.Name;
            return View(model);
        }

        [HttpPost]
        public ActionResult UserInfo(UserModel model, HttpPostedFileBase AnhUpload, HttpPostedFileBase FileUpload)
        {
            var users = GetUsers();
            var user = users.Find(u => u.Username == model.Username);
            if (user == null)
                return RedirectToAction("Index", "Home");

            // Cập nhật chung
            user.Role = model.Role;
            user.DichVu = model.DichVu;

            if (model.Role == "UngVien")
            {
                user.HoTen = model.HoTen;
                user.NgaySinh = model.NgaySinh;
                user.GioiTinh = model.GioiTinh;
                user.DiaChi = model.DiaChi;
                user.SoDienThoai = model.SoDienThoai;

                if (AnhUpload != null && AnhUpload.ContentLength > 0)
                    user.AnhUngVienPath = SaveFile(AnhUpload);

                if (FileUpload != null && FileUpload.ContentLength > 0)
                    user.CvPath = SaveFile(FileUpload);
            }
            else if (model.Role == "NhaTuyenDung")
            {
                user.TenCongTy = model.TenCongTy;
                user.TenNguoiDieuHanh = model.TenNguoiDieuHanh;
                user.DiaChiTruSo = model.DiaChiTruSo;
                user.SoChiNhanh = model.SoChiNhanh;
                user.NamBatDau = model.NamBatDau;
                user.MaSoThue = model.MaSoThue;
                user.SoDienThoai = model.SoDienThoai;

                if (AnhUpload != null && AnhUpload.ContentLength > 0)
                    user.AnhNhaTuyenDungPath = SaveFile(AnhUpload);

                if (FileUpload != null && FileUpload.ContentLength > 0)
                    user.FileChungThucPath = SaveFile(FileUpload);
            }

            // =============================
            //   LOGIC QUAN TRỌNG: 7 NGÀY
            // =============================

            if (user.InfoCompletedDate == null)
            {
                // Lần đầu hoàn thành thông tin
                user.InfoCompletedDate = DateTime.Now;
            }
            else
            {
                // Đây là lưu thông tin đang chỉnh sửa → reset thời gian
                user.InfoCompletedDate = DateTime.Now;
            }

            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("UserInfo");
        }

        // ========================
        //       EDIT INFO
        // ========================
        public ActionResult EditUserInfo()
        {
            var user = Session["User"] as UserModel;

            if (user == null)
                return RedirectToAction("Login", "Account");

            return View(user);
        }

        [HttpPost]
        public ActionResult EditUserInfo(
    UserModel model,
    HttpPostedFileBase AnhUngVien,
    HttpPostedFileBase AnhNhaTuyenDung,
    HttpPostedFileBase CvFile,
    HttpPostedFileBase FileChungThuc)
        {
            // Kiểm tra session
            var user = Session["User"] as UserModel;
            if (user == null)
                return RedirectToAction("Login");

            if (!ModelState.IsValid)
                return View(model);

            // Giữ dữ liệu cũ nếu không upload file mới
            model.AnhUngVienPath = user.AnhUngVienPath;
            model.AnhNhaTuyenDungPath = user.AnhNhaTuyenDungPath;
            model.CvPath = user.CvPath;
            model.FileChungThucPath = user.FileChungThucPath;

            // Upload ảnh ứng viên
            if (AnhUngVien != null && AnhUngVien.ContentLength > 0)
                model.AnhUngVienPath = SaveFile(AnhUngVien);

            // Upload ảnh nhà tuyển dụng
            if (AnhNhaTuyenDung != null && AnhNhaTuyenDung.ContentLength > 0)
                model.AnhNhaTuyenDungPath = SaveFile(AnhNhaTuyenDung);

            // Upload CV
            if (CvFile != null && CvFile.ContentLength > 0)
                model.CvPath = SaveFile(CvFile);

            // Upload file chứng thực
            if (FileChungThuc != null && FileChungThuc.ContentLength > 0)
                model.FileChungThucPath = SaveFile(FileChungThuc);

            // Cập nhật thời gian hoàn thành
            model.InfoCompletedDate = DateTime.Now;

            // Lưu lại user vào session
            Session["User"] = model;

            TempData["msg"] = "Cập nhật thông tin thành công!";

            // ➤ Quay lại UserInfo
            return RedirectToAction("UserInfo", "Account");
        }

        // ========================
        //       HELPER FUNCTIONS
        // ========================
        private string SaveFile(HttpPostedFileBase file)
        {
            var ext = System.IO.Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString() + ext;
            var path = Server.MapPath("~/Uploads/" + fileName);

            file.SaveAs(path);

            return "/Uploads/" + fileName;
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return false;
            if (phone.Length != 10)
                return false;
            if (!phone.StartsWith("0"))
                return false;
            return phone.All(char.IsDigit);
        }
    }
}