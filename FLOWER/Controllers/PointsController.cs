using System;
using System.Linq;
using System.Web.Mvc;
using FLOWER.Models;

namespace FLOWER.Controllers
{
    public class PointsController : Controller
    {
        private FlowerContext db = new FlowerContext();

        // GET: /Points/Deposit
        public ActionResult Deposit()
        {
            // 檢查登入狀態
            if (Session["member"] == null) return RedirectToAction("Login", "Members");

            var user = Session["member"] as Member;
            // 重新從資料庫抓取最新點數，確保顯示正確
            var member = db.Members.Find(user.Id);
            return View(member);
        }

        // POST: /Points/ProcessDeposit
        [HttpPost]
        public JsonResult ProcessDeposit(int amount)
        {
            try
            {
                var user = Session["member"] as Member;
                if (user == null) return Json(new { success = false, message = "登入已過期" });

                var member = db.Members.Find(user.Id);
                if (member == null) return Json(new { success = false, message = "找不到會員資料" });

                // --- 階梯式點數邏輯 ---
                int bonusPoints = 0;
                if (amount == 1000) bonusPoints = 1100;
                else if (amount == 2000) bonusPoints = 2500;
                else if (amount == 3000) bonusPoints = 4000;
                else return Json(new { success = false, message = "無效的儲值金額" });

                // 執行累加
                member.Points += bonusPoints;
                db.SaveChanges();

                // 同步更新 Session
                user.Points = member.Points;
                Session["member"] = user;

                return Json(new
                {
                    success = true,
                    added = bonusPoints,
                    newTotal = member.Points
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "系統錯誤：" + ex.Message });
            }
        }
    }
}