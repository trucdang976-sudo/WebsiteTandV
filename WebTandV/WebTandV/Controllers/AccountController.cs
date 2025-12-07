using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace WebTandV.Controllers
{
    public class AccountController : Controller
    {
        private const string SessionUserListKey = "UserList";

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

        [HttpPost]
        public ActionResult Register(string Username, string Email, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                TempData["ErrorMessage"] = "Mật khẩu xác nhận không đúng";
                return RedirectToAction("Index", "Home");
            }

            var users = GetUsers();
            if (users.Exists(u => u.Username == Username))
            {
                TempData["ErrorMessage"] = "Tên đăng nhập đã tồn tại";
                return RedirectToAction("Index", "Home");
            }

            users.Add(new UserModel { Username = Username, Password = Password, Email = Email });
            Session[SessionUserListKey] = users;

            FormsAuthentication.SetAuthCookie(Username, false);
            TempData["SuccessMessage"] = $"Chào mừng {Username} đã đăng ký thành công!";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult Login(string Username, string Password)
        {
            var users = GetUsers();
            var user = users.Find(u => u.Username == Username && u.Password == Password);
            if (user != null && !string.Equals(user.Username, "admin", StringComparison.OrdinalIgnoreCase))
            {
                FormsAuthentication.SetAuthCookie(Username, false);
                TempData["SuccessMessage"] = "Đăng nhập thành công!";
                return RedirectToAction("Index", "Home");
            }

            TempData["ErrorMessage"] = "Tên đăng nhập hoặc mật khẩu không đúng";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Review");
        }

        // GET Review
        public ActionResult Review()
        {
            return View();
        }

        // POST Review
        [HttpPost]
        public ActionResult Review(int? Rating, string Comment)
        {
            if (Rating == null)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn mức đánh giá.";
                return RedirectToAction("Review");
            }

            TempData["SuccessMessage"] = "Cảm ơn bạn đã gửi đánh giá!";
            return RedirectToAction("Index", "Home");
        }

        // GET UserInfo
        public ActionResult UserInfo()
        {
            var username = User.Identity.Name;
            var users = GetUsers();
            var user = users.Find(u => u.Username == username);

            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(user);
        }
        // POST UserInfo (lưu thông tin)
        [HttpPost]
        public ActionResult UserInfo(UserModel model, HttpPostedFileBase AnhUpload, HttpPostedFileBase FileUpload)
        {
            var users = GetUsers();
            var user = users.Find(u => u.Username == model.Username);
            if (user == null)
                return RedirectToAction("Index", "Home");

            // Validate số điện thoại
            if (!IsValidPhone(model.SoDienThoai))
            {
                ModelState.AddModelError("SoDienThoai", "Số điện thoại phải có 10 số, bắt đầu bằng số 0 và không chứa ký tự khác.");
                return View(model);
            }

            // Cập nhật thông tin người dùng
            user.Role = model.Role;
            if (model.Role == "UngVien")
            {
                user.HoTen = model.HoTen;
                user.NgaySinh = model.NgaySinh;
                user.GioiTinh = model.GioiTinh;
                user.DiaChi = model.DiaChi;
                user.SoDienThoai = model.SoDienThoai;

                // Lưu file ảnh, CV nếu upload
                if (AnhUpload != null && AnhUpload.ContentLength > 0)
                {
                    var path = SaveFile(AnhUpload);
                    user.AnhUngVienPath = path;
                }
                if (FileUpload != null && FileUpload.ContentLength > 0)
                {
                    var path = SaveFile(FileUpload);
                    user.CvPath = path;
                }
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

                // Lưu file ảnh, chứng thực nếu upload
                if (AnhUpload != null && AnhUpload.ContentLength > 0)
                {
                    var path = SaveFile(AnhUpload);
                    user.AnhNhaTuyenDungPath = path;
                }
                if (FileUpload != null && FileUpload.ContentLength > 0)
                {
                    var path = SaveFile(FileUpload);
                    user.FileChungThucPath = path;
                }
            }

            user.InfoCompletedDate = DateTime.Now;

            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("UserInfo");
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

        private string SaveFile(HttpPostedFileBase file)
        {
            var ext = System.IO.Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString() + ext;
            var path = Server.MapPath("~/Uploads/" + fileName);
            file.SaveAs(path);
            return "/Uploads/" + fileName;
        }

        public ActionResult EditUserInfo()
        {
            var username = User.Identity.Name;
            var users = GetUsers();
            var user = users.Find(u => u.Username == username);

            if (user == null || user.InfoCompletedDate == null)
                return RedirectToAction("UserInfo");

            // Kiểm tra thời gian có được sửa chưa
            if ((DateTime.Now - user.InfoCompletedDate.Value).TotalDays < 7)
            {
                TempData["ErrorMessage"] = "Chỉ được sửa thông tin sau 7 ngày kể từ khi hoàn thành.";
                return RedirectToAction("UserInfo");
            }

            return View("UserInfo", user); // Dùng lại view UserInfo.cshtml cho edit
        }
    }

    public class UserModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        // Thông tin cơ bản bổ sung
        public string Role { get; set; } // "UngVien" hoặc "NhaTuyenDung"

        // Dành cho Ứng viên
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string AnhUngVienPath { get; set; }
        public string CvPath { get; set; }

        // Dành cho Nhà tuyển dụng
        public string TenCongTy { get; set; }
        public string TenNguoiDieuHanh { get; set; }
        public string DiaChiTruSo { get; set; }
        public int? SoChiNhanh { get; set; }
        public int? NamBatDau { get; set; }
        public string MaSoThue { get; set; }
        public string AnhNhaTuyenDungPath { get; set; }
        public string FileChungThucPath { get; set; }

        // Thời điểm hoàn thành thông tin
        public DateTime? InfoCompletedDate { get; set; }
    }

}