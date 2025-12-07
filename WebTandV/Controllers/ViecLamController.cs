using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Controllers
{
    public class ViecLamController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        // GET: ViecLam
        public ActionResult Index(int? chudeId)
        {
            // Lấy danh sách chủ đề cho dropdown lọc
            ViewBag.ChuDes = db.NGANHNGHEs
                               .OrderBy(x => x.TenChuDe)
                               .ToList();
            ViewBag.Selected = chudeId;

            // Query việc làm
            var viecLams = db.VIECLAMs
                 .Include("CONGTY")
                .Include("CHUDE")
                .AsQueryable();

            // Nếu chọn chủ đề
            if (chudeId.HasValue)
            {
                viecLams = viecLams.Where(v => v.MaChuDe == chudeId.Value);
            }

            return View(viecLams
                .OrderByDescending(v => v.NgayDang)
                .ToList());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}