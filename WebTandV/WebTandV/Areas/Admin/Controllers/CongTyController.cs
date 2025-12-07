using System.Linq;
using System.Web.Mvc;
using WebTandV.Models;   // EF Model
using System.Data.Entity;

namespace WebTandV.Areas.Admin.Controllers
{
    public class CongTyController : Controller
    {
        websiteEntities2 db = new websiteEntities2();

        // ================= LIST =================
        public ActionResult Index()
        {
            var list = db.CONGTY.OrderByDescending(c => c.MaCT).ToList();
            return View(list);
        }

        // ================= DETAILS =================
        public ActionResult Details(int id)
        {
            var ct = db.CONGTY.FirstOrDefault(x => x.MaCT == id);
            if (ct == null) return HttpNotFound();

            return View(ct);
        }

        // ================= DELETE =================
        public ActionResult Delete(int id)
        {
            var ct = db.CONGTY.FirstOrDefault(x => x.MaCT == id);
            if (ct == null) return HttpNotFound();

            return View(ct);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var ct = db.CONGTY.Find(id);
            if (ct == null) return HttpNotFound();

            db.CONGTY.Remove(ct);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
