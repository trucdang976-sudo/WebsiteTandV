using System.Linq;
using System.Web.Mvc;
using WebTandV.Models;   // đổi đúng namespace Model của bạn

namespace WebTandV.Areas.Admin.Controllers
{
    public class DanhMucCongViecController : System.Web.Mvc.Controller
    {
        websiteEntities2 db = new websiteEntities2();

        // ================================
        //    DANH SÁCH DANH MỤC VIỆC LÀM
        // ================================
        public ActionResult Index()
        {
            var list = db.DanhMucCongViec.ToList();
            return View(list);
        }

        // ================================
        //              THÊM
        // ================================
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(DanhMucCongViec model)
        {
            if (ModelState.IsValid)
            {
                db.DanhMucCongViec.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ================================
        //              SỬA
        // ================================
        public ActionResult Edit(int id)
        {
            var dm = db.DanhMucCongViec.Find(id);
            return View(dm);
        }

        [HttpPost]
        public ActionResult Edit(DanhMucCongViec model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ================================
        //              XÓA
        // ================================
        public ActionResult Delete(int id)
        {
            var dm = db.DanhMucCongViec.Find(id);
            return View(dm);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirm(int id)
        {
            var dm = db.DanhMucCongViec.Find(id);
            db.DanhMucCongViec.Remove(dm);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
