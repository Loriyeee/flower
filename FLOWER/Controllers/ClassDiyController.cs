using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;
using System.Data.Entity;

namespace FLOWER.Controllers
{
    public class ClassDiyController : Controller
    {
        private FlowerContext db = new FlowerContext();

        // ✅ 店家首頁：查看自己建立的 DIY 課程
        public ActionResult Index()
        {
            if (Session["StoreID"] == null) return RedirectToAction("Login", "Members");

            int sID = (int)Session["StoreID"];
            var myClasses = db.Classdiys.ToList().Where(c => c.StoreID == sID);
            return View(myClasses);
        }

        // ✅ 新增課程頁面 (Get)
        public ActionResult Create()
        {
            return View();
        }

        // ✅ 儲存課程邏輯 (Post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Classdiy classdiy)
        {
            if (Session["StoreID"] == null) return RedirectToAction("Login", "Members");

            classdiy.StoreID = (int)Session["StoreID"];

            if (ModelState.IsValid)
            {
                db.Classdiys.Add(classdiy);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(classdiy);
        }

        // ✅ 暫時註解查看預定，等同學建好資料表再開啟
        /*
        public ActionResult ViewBookings(int id)
        {
             // 這裡會報錯是因為 db 裡還沒有 ClassBookings
             return View();
        }
        */
    }
}