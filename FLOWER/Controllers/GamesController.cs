using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;
using System.Data.Entity; // 確保有這行

namespace FLOWER.Controllers
{
    public class GameController : Controller
    {
        private FlowerContext db = new FlowerContext();

        public ActionResult Game()
        {
            return View("~/Views/GAME/game.cshtml");
        }

        [HttpPost]
        public ActionResult AddPoints(int points)
        {
            try
            {
                // 1. 取得 Session 中的會員物件
                var userInSession = Session["member"] as Member;
                if (userInSession == null)
                {
                    return Json(new { success = false, message = "請重新登入" });
                }

                // 2. 直接從資料庫抓取該 ID 的最新記錄 (不使用快取)
                var memberInDb = db.Members.Find(userInSession.Id);

                if (memberInDb == null)
                {
                    return Json(new { success = false, message = "找不到會員" });
                }

                // 3. 【核心修正】強制累加邏輯
                // 確保原本的點數不是 null，然後進行加法
                int currentPoints = memberInDb.Points; // 如果你的欄位是 int? 請改為 (memberInDb.Points ?? 0)
                int newTotal = currentPoints + points;

                memberInDb.Points = newTotal;

                // 4. 存回資料庫
                db.Entry(memberInDb).State = EntityState.Modified;
                db.SaveChanges();

                // 5. 【同步關鍵】更新 Session，讓前端顯示立刻變動
                userInSession.Points = newTotal;
                Session["member"] = userInSession;

                return Json(new
                {
                    success = true,
                    oldPoints = currentPoints,
                    added = points,
                    totalPoints = newTotal
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "發生錯誤：" + ex.Message });
            }
        }
    }
}