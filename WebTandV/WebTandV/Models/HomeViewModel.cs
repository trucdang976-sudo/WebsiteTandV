using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebTandV.Models
{
    public class HomeViewModel
    {
        public List<VIECLAM> NewJobs { get; set; }
        public List<VIECLAM> HotJobs { get; set; }
        public List<VIECLAM> AllJobs { get; set; }
        public List<CONGTY> HotCompanies { get; set; }
        public List<TINTUC> TinTucs { get; set; }
    }
}