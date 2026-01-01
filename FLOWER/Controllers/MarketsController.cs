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
    public class MarketsController : Controller
    {
        private FlowerContext db = new FlowerContext();

        public ActionResult GoShopping(string selectedPlace, string selectedDate)
        {
            var markets = db.Markets
                .Where(m => m.IsActive);

            // 地區篩選
            if (!string.IsNullOrEmpty(selectedPlace) && selectedPlace != "全部地點")
            {
                markets = markets.Where(m => m.Place == selectedPlace);
            }

            // 日期篩選（加 Trim 防止格式不一樣）
            if (!string.IsNullOrEmpty(selectedDate))
            {
                markets = markets.Where(m => m.Date.Trim() == selectedDate.Trim());
            }

            var marketList = markets
                .OrderByDescending(m => m.Date)
                .ToList();

            // 地區下拉清單
            var placeList = db.Markets
                .Where(m => m.IsActive)
                .Select(m => m.Place)
                .Distinct()
                .OrderBy(p => p)
                .ToList();
            placeList.Insert(0, "全部地點");

            ViewBag.PlaceList = new SelectList(placeList, selectedPlace);
            ViewBag.SelectedDate = selectedDate;

            return View(marketList);
        }



        /*     public ActionResult GoShopping()
             {
                 var markets = db.Markets
                     .Where(m => m.IsActive)
                     .OrderByDescending(m => m.Date)
                     .ToList();
                 return View(markets);
             }
       */
        // GET: Markets
        public ActionResult Index()
        {
            return View(db.Markets.ToList());
        }

        // GET: Markets/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Market market = db.Markets.Find(id);
            if (market == null)
            {
                return HttpNotFound();
            }
            return View(market);
        }

        // GET: Markets/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Markets/Create
        // 若要避免過量張貼攻擊，請啟用您要繫結的特定屬性。
        // 如需詳細資料，請參閱 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Title,Content,Place,ImagePath,Date,IsActive,Mark")] Market market)
        {
            if (ModelState.IsValid)
            {
                db.Markets.Add(market);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(market);
        }

        // GET: Markets/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Market market = db.Markets.Find(id);
            if (market == null)
            {
                return HttpNotFound();
            }
            return View(market);
        }

        // POST: Markets/Edit/5
        // 若要避免過量張貼攻擊，請啟用您要繫結的特定屬性。
        // 如需詳細資料，請參閱 https://go.microsoft.com/fwlink/?LinkId=317598。
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,Content,Place,ImagePath,Date,IsActive,Mark")] Market market)
        {
            if (ModelState.IsValid)
            {
                db.Entry(market).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(market);
        }

        // GET: Markets/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Market market = db.Markets.Find(id);
            if (market == null)
            {
                return HttpNotFound();
            }
            return View(market);
        }

        // POST: Markets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Market market = db.Markets.Find(id);
            db.Markets.Remove(market);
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
