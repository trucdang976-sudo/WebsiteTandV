using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebTandV.Models;

namespace WebTandV.Controllers
{
    public class CongTyController : Controller
    {
        private WebsiteDbContext db = new WebsiteDbContext();

        public ActionResult Index(string location)
        {
            ViewBag.SelectedLocation = location;

            var companies = db.CONGTYs.AsQueryable();

            if (!string.IsNullOrEmpty(location))
            {
                companies = companies.Where(c => c.DiaChi.Contains(location));
            }

            return View(companies.ToList());
        }
    }
}