using System.Linq;
using System.Web.Mvc;
using WebTandV.Models;   // kiểm tra đúng namespace Model của bạn

namespace WebTandV.Areas.Admin.Controllers
{
    public class UngVienController : System.Web.Mvc.Controller
    {
        websiteEntities2 db = new websiteEntities2(); // DbContext của bạn

        // ========== DANH SÁCH ỨNG VIÊN ==========
        public ActionResult Index()
        {
            var list = db.UNGVIEN
                         .OrderByDescending(x => x.NgayTao)
                         .ToList();

            return View(list);
        }

        // ========== XEM CHI TIẾT ==========
        public ActionResult Details(int id)
        {
            var uv = db.UNGVIEN.Find(id);
            if (uv == null)
            {
                return HttpNotFound();
            }

            return View(uv);
        }

        // ========== XÓA ỨNG VIÊN ==========
        public ActionResult Delete(int id)
        {
            var uv = db.UNGVIEN.Find(id);
            if (uv == null)
            {
                return HttpNotFound();
            }

            db.UNGVIEN.Remove(uv);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
