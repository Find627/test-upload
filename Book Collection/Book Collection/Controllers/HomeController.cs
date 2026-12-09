using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Book_Collection.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        public ActionResult Index()
        {
            ViewBag.Message = "欢迎来到我的网站";
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "关于这个网站";
            return View();
        }

    }
}