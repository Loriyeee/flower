using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;

namespace FLOWER.Controllers
{
    public class HomeController : Controller
    {
        private FlowerContext db = new FlowerContext();

        public ActionResult Index()
        {

            var data = db.HomeShows
                         .Where(h => h.IsActive)
                         .OrderBy(h => h.SortOrder)
                         .ToList();

            return View(data);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }


    }
}