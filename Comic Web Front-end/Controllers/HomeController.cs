using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SLD521_FA2_10242.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        public ActionResult LatestNews()
        {
            ViewBag.Message = "Your contact page.";

            return Redirect("https://www.marvel.com/articles");
        }
        public ActionResult Location()
        {
            ViewBag.Message = "This Is My Location Page";

            return View();
        }
        public ActionResult Favorites()
        {
            ViewBag.Message = "This Is My Favorite Page:";

            return View();
        }
    }
}