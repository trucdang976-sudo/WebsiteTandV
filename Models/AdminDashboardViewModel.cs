using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebTandV.Controllers;

namespace WebTandV.Models
{
    public class AdminDashboardViewModel
    {
        public List<CONGTY> CongTys { get; set; }
        public List<VIECLAM> TinTuyenDungs { get; set; }
    }
}