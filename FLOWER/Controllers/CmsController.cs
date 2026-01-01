using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FLOWER.Controllers
{
    public class CmsController : Controller
    {
        // GET: Cms
        public ActionResult Index()
        {
            return View("Admin");
        }
    }
}