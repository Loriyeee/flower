using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using FLOWER.Models;
using FLOWER.Models.ViewModels;
using FLOWER.ViewModels;


namespace FLOWER.Controllers
{
    public class CardController : Controller
    {
        
        private FlowerContext db = new FlowerContext();


        // 📸 前台打卡頁面 (GET)
        // 📸 前台打卡頁面 (GET)
        public ActionResult CheckIn()
        {
            var now = DateTime.Now;
            var current = db.CheckInEvents.FirstOrDefault(e => e.IsCurrent && !e.IsClosed &&
                e.StartDate <= now && e.EndDate >= now);

            var user = Session["member"] as Member;
            if (user == null)
            {
                TempData["CheckInAlert"] = "🔒 請先登入會員後再進行打卡。";
                return RedirectToAction("Login", "Members");
            }

            return View(current);
        }


        // 📸 前台打卡處理 (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckIn(int EventId, string InputCode)
        {
            var user = Session["member"] as Member;
            if (user == null)
                return RedirectToAction("Login", "Members");

            var ev = db.CheckInEvents.Find(EventId);

            // 檢查活動是否存在及密碼正確性
            if (ev == null || ev.IsClosed || ev.Code != InputCode)
            {
                TempData["CheckInAlert"] = "❌ 活動不存在或密碼錯誤";
                return RedirectToAction("CheckIn");
            }

            // 檢查是否已打卡
            bool alreadyCheckedIn = db.CheckInRecords.Any(r => r.MemberId == user.Id && r.EventId == ev.Id);
            if (alreadyCheckedIn)
            {
                TempData["CheckInAlert"] = "⚠️ 您已打過卡囉！";
                return RedirectToAction("CheckIn");
            }

            // 新增打卡紀錄
            db.CheckInRecords.Add(new CheckInRecord
            {
                MemberId = user.Id,
                EventId = ev.Id,
                CheckInTime = DateTime.Now
            });
            db.SaveChanges();

            TempData["CheckInAlert"] = "✅ 打卡成功！記得來領取小禮物唷～";
            return RedirectToAction("Record");
        }


        // 📂 查詢紀錄
        public ActionResult Record()
        {
            var user = Session["member"] as Member;
            if (user == null)
            {
                TempData["Msg"] = "🔒 請先登入會員後再查詢紀錄。";
                return View(model: null);
            }

            var data = (from record in db.CheckInRecords
                        join ev in db.CheckInEvents on record.EventId equals ev.Id
                        where record.MemberId == user.Id
                        orderby record.CheckInTime descending
                        select new CheckInRecordViewModel
                        {
                            EventTitle = ev.Title,
                            CheckInTime = record.CheckInTime
                        }).ToList();

            return View(data);
        }



        // 🏆 得獎名單
        public ActionResult Winner()
        {
            var list = (from w in db.CheckInWinners
                        join e in db.CheckInEvents on w.EventId equals e.Id
                        join m in db.Members on w.MemberId equals m.Id
                        orderby w.CreatedAt descending
                        select new CheckInWinnerViewModel
                        {
                            EventTitle = e.Title,
                            MemberAccount = m.Account,
                            MemberName = m.Name,
                            Prize = w.Prize,
                            Point = w.Point,
                            CreatedAt = w.CreatedAt
                        }).ToList();

            return View(list);
        }

        // ================= 後台 ================= //
        // ➕ 建立活動
        public ActionResult EventCreate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EventCreate(CheckInEvent model)
        {
            model.CreatedAt = DateTime.Now;
            model.IsClosed = false;
            model.IsCurrent = false;
            db.CheckInEvents.Add(model);
            db.SaveChanges();
            return RedirectToAction("EventList");
        }

        // ✏️ 編輯活動
        public ActionResult EventEdit(int id)
        {
            var ev = db.CheckInEvents.Find(id);
            if (ev == null) return HttpNotFound();
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EventEdit(CheckInEvent model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 防止錯誤的日期被寫入資料庫
            if (!model.StartDate.HasValue || model.StartDate.Value.Year < 1900 ||
                !model.EndDate.HasValue || model.EndDate.Value.Year < 1900)
            {
                ModelState.AddModelError("", "⚠️ 請填寫有效的起訖日期（不可為空或早於 1900 年）");
                return View(model);
            }

            // 記得不要用 AutoMapper 直接更新，要讓 Entity 追蹤原物件
            var original = db.CheckInEvents.Find(model.Id);
            if (original != null)
            {
                original.Title = model.Title;
                original.Description = model.Description;
                original.Code = model.Code;
                original.StartDate = model.StartDate;
                original.EndDate = model.EndDate;
                // 不能改 IsClosed / IsCurrent，除非有按鈕處理
                db.SaveChanges();
            }

            return RedirectToAction("EventList");
        }



        // ✅ 指定目前活動
        public ActionResult EventSetCurrent(int id)
        {
            foreach (var e in db.CheckInEvents) e.IsCurrent = false;
            var now = db.CheckInEvents.Find(id);
            if (now != null) now.IsCurrent = true;
            db.SaveChanges();
            return RedirectToAction("EventList");
        }

        // ✅ 結案活動
        public ActionResult EventClose(int id)
        {
            var ev = db.CheckInEvents.Find(id);
            if (ev != null)
            {
                ev.IsClosed = true;
                db.SaveChanges();
            }
            return RedirectToAction("EventList");
        }

        // 🎯 後台中獎名單管理頁
        public ActionResult WinnerManage()
        {
            var list = db.CheckInWinners.OrderByDescending(w => w.CreatedAt).ToList();
            return View(list);
        }

        // ➕ 新增得獎者
        public ActionResult WinnerCreate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult WinnerCreate(CheckInWinner model)
        {
            model.CreatedAt = DateTime.Now;
            db.CheckInWinners.Add(model);
            db.SaveChanges();
            return RedirectToAction("WinnerManage");
        }

        // ❌ 刪除得獎者
        public ActionResult WinnerDelete(int id)
        {
            var win = db.CheckInWinners.Find(id);
            if (win != null)
            {
                db.CheckInWinners.Remove(win);
                db.SaveChanges();
            }
            return RedirectToAction("WinnerManage");
        }


        //抽獎相關 
        public ActionResult DrawWinners(int id)
        {
            var ev = db.CheckInEvents.Find(id);
            if (ev == null) return HttpNotFound();

            ViewBag.EventId = id;
            ViewBag.EventTitle = ev.Title;

            return View();
        }


        //抽獎邏輯
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DrawWinners(int EventId, int WinnerCount, string Prize)
        {
            var ev = db.CheckInEvents.Find(EventId);
            if (ev == null)
            {
                TempData["Msg"] = "找不到指定活動。";
                return RedirectToAction("EventList");
            }

            var existingWinners = db.CheckInWinners
                                    .Where(w => w.EventId == EventId)
                                    .Select(w => w.MemberId)
                                    .ToHashSet();

            var eligible = db.CheckInRecords
                             .Where(r => r.EventId == EventId && !existingWinners.Contains(r.MemberId))
                             .Select(r => r.MemberId)
                             .Distinct()
                             .ToList();

            if (!eligible.Any())
            {
                TempData["Msg"] = "沒有符合資格的會員（可能已全部中獎）";
                return RedirectToAction("EventList");
            }

            var rnd = new Random();
            var winners = eligible.OrderBy(x => rnd.Next()).Take(WinnerCount).ToList();

            foreach (var memberId in winners)
            {
                db.CheckInWinners.Add(new CheckInWinner
                {
                    EventId = EventId,
                    MemberId = memberId,
                    Prize = Prize,
                    CreatedAt = DateTime.Now
                });
            }

            db.SaveChanges();
            TempData["Msg"] = $"🎉 成功抽出 {winners.Count} 位得獎者！";
            return RedirectToAction("EventList");
        }


        //得獎者管理
        public ActionResult WinnerManageByEvent(int id)
        {
            var list = (from w in db.CheckInWinners
                        join e in db.CheckInEvents on w.EventId equals e.Id
                        join m in db.Members on w.MemberId equals m.Id
                        where w.EventId == id
                        orderby w.CreatedAt descending
                        select new WinnerManageViewModel
                        {
                            Id = w.Id,
                            EventId = w.EventId,
                            EventTitle = e.Title,
                            MemberAccount = m.Account,
                            MemberName = m.Name,
                            Prize = w.Prize,
                            Point = w.Point,
                            CreatedAt = w.CreatedAt
                        }).ToList();

            ViewBag.EventTitle = db.CheckInEvents.Find(id)?.Title;
            return View(list);
        }




        // GET: Card/WinnerEdit/5
        public ActionResult WinnerEdit(int id)
        {
            var winner = db.CheckInWinners.Find(id);
            if (winner == null) return HttpNotFound();

            ViewBag.Member = db.Members.Find(winner.MemberId);
            ViewBag.Event = db.CheckInEvents.Find(winner.EventId);

            return View(winner);
        }

        // POST: Card/WinnerEdit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult WinnerEdit(CheckInWinner model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var original = db.CheckInWinners.Find(model.Id);
            if (original != null)
            {
                original.Prize = model.Prize;
                original.Point = model.Point;
                db.SaveChanges();
                TempData["Msg"] = "✅ 得獎資料修改成功";
                return RedirectToAction("WinnerManageByEvent", new { id = original.EventId });
            }

            return View(model);
        }

        //跑馬燈
        public PartialViewResult Marquee()
        {
            var current = db.CheckInEvents
                .FirstOrDefault(e => e.IsCurrent && !e.IsClosed);

            return PartialView("Marquee", current);
        }


        public ActionResult EventList(string status)
            {
                var user = Session["member"] as Member;
                if (user == null || user.Role != "Admin")
                    return RedirectToAction("Login", "Members");

                var events = db.CheckInEvents.AsQueryable();

                switch (status)
                {
                    case "active":
                        events = events.Where(e => !e.IsClosed);
                        break;
                    case "closed":
                        events = events.Where(e => e.IsClosed);
                        break;
                }

                var list = events.OrderByDescending(e => e.StartDate).ToList();

                var result = list.Select(e => new CheckInEventViewModel
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    Code = e.Code,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    IsClosed = e.IsClosed,
                    IsCurrent = e.IsCurrent,
                    CheckInCount = db.CheckInRecords.Count(r => r.EventId == e.Id)
                }).ToList();

                ViewBag.CurrentStatus = status ?? "all";
                return View(result);
            }



}
}
