using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;

namespace FLOWER.Controllers
{
    public class HomeShowsController : Controller
    {
        private FlowerContext db = new FlowerContext();

        // GET: HomeShows
        public ActionResult Index()
        {
            return View(db.HomeShows.ToList());
        }

        // GET: HomeShows/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HomeShow homeShow = db.HomeShows.Find(id);
            if (homeShow == null)
            {
                return HttpNotFound();
            }
            return View(homeShow);
        }

        // GET: HomeShows/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: HomeShows/Create
        // 若要避免過量張貼攻擊，請啟用您要繫結的特定屬性。
        // 如需詳細資料，請參閱 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Title,Description,ImagePath,LinkUrl,Category,SortOrder,IsActive")] HomeShow homeShow)
        {
            if (ModelState.IsValid)
            {
                db.HomeShows.Add(homeShow);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(homeShow);
        }

        // GET: HomeShows/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HomeShow homeShow = db.HomeShows.Find(id);
            if (homeShow == null)
            {
                return HttpNotFound();
            }
            return View(homeShow);
        }

        // POST: HomeShows/Edit/5
        // 若要避免過量張貼攻擊，請啟用您要繫結的特定屬性。
        // 如需詳細資料，請參閱 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,Description,ImagePath,LinkUrl,Category,SortOrder,IsActive")] HomeShow homeShow)
        {
            if (ModelState.IsValid)
            {
                db.Entry(homeShow).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(homeShow);
        }

        // GET: HomeShows/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HomeShow homeShow = db.HomeShows.Find(id);
            if (homeShow == null)
            {
                return HttpNotFound();
            }
            return View(homeShow);
        }

        // POST: HomeShows/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            HomeShow homeShow = db.HomeShows.Find(id);
            db.HomeShows.Remove(homeShow);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
