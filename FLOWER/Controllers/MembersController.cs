using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;

namespace FLOWER.Controllers
{
    public class MembersController : Controller
    {
        private FlowerContext db = new FlowerContext();

        // GET: Members/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Members/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Member member)
        {
            if (ModelState.IsValid)
            {
                var exists = db.Members.FirstOrDefault(m => m.Account == member.Account);
                if (exists != null)
                {
                    ModelState.AddModelError("Account", "此帳號已存在");
                    return View(member);
                }

                if (member.Account.ToLower() == "vital")
                {
                    member.Role = "Admin";
                }
                else
                {
                    member.Role = "User";
                }

                db.Members.Add(member);
                db.SaveChanges();

                // ✅ 改為跳轉到成功畫面，不自動登入
                TempData["Message"] = "註冊成功，請重新登入";
                return RedirectToAction("Login");
            }

            return View(member);
        }

        // GET: Members/Login
        public ActionResult Login()
        {
            return View();
        }


        // POST: Members/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string account, string password)
        {
            var member = db.Members.FirstOrDefault(m => m.Account == account && m.Password == password);
            if (member != null)
            {
                Session["member"] = member;

                // ⬇️ 找目前活動（IsCurrent=true 且未結案，且日期符合）
                var activeEvent = db.CheckInEvents
                    .FirstOrDefault(e =>
                        e.IsCurrent &&
                        !e.IsClosed &&
                        (e.StartDate == null || e.StartDate <= DateTime.Now) &&
                        (e.EndDate == null || e.EndDate >= DateTime.Now));

                // ⬇️ 建立 TempData 訊息（有活動就加上密碼）
                if (activeEvent != null)
                {
                    var msg = $"🌸 歡迎回來，{member.Name}！<br>" +
                              $"🎯 目前活動：<strong>{activeEvent.Title}</strong><br>" +
                              $"🔐 打卡密碼：<strong style='color:#c77a9b'>{activeEvent.Code}</strong>";
                    TempData["WelcomeMsg"] = HttpUtility.JavaScriptStringEncode(msg, true);
                }
                else
                {
                    TempData["WelcomeMsg"] = HttpUtility.JavaScriptStringEncode(
                        $"🌸 歡迎回來，{member.Name}！", true);
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Msg = "❌ 帳號或密碼錯誤";
            return View();
        }



        public ActionResult Logout()
        {
            Session["member"] = null;
            TempData["WelcomeMsg"] = "👋 已成功登出，期待再見到你！";
            return RedirectToAction("Index", "Home");
        }

        // GET: Members/Profile
        public ActionResult ProfilePage()
        {
            var member = Session["member"] as Member;
            if (member == null)
            {
                return RedirectToAction("Login");
            }

            var dbMember = db.Members.Find(member.Id);
            return View(dbMember);
        }

        // GET: Members/Edit
        public ActionResult Edit()
        {
            var member = Session["member"] as Member;
            if (member == null)
            {
                return RedirectToAction("Login");
            }

            var dbMember = db.Members.Find(member.Id);
            return View(dbMember);
        }

        // POST: Members/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Member formMember, string OldPassword, string NewPassword, string ConfirmPassword)
        {
            var sessionMember = Session["member"] as Member;
            if (sessionMember == null)
                return RedirectToAction("Login");

            var dbMember = db.Members.Find(sessionMember.Id);
            if (dbMember == null)
                return HttpNotFound();

            // ✅ 檢查原密碼
            if (dbMember.Password != OldPassword)
            {
                ModelState.AddModelError("OldPassword", "原密碼錯誤");
                return View(formMember);
            }

            // ✅ 若有填新密碼才做更新（否則保留原本密碼）
            if (!string.IsNullOrWhiteSpace(NewPassword))
            {
                if (NewPassword != ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "新密碼與確認密碼不一致");
                    return View(formMember);
                }

                dbMember.Password = NewPassword;
            }

            // ✅ 更新其他欄位
            dbMember.Email = formMember.Email;
            dbMember.Address = formMember.Address;
            dbMember.LineID = formMember.LineID;

            try
            {
                db.SaveChanges();
                Session["member"] = dbMember;
                TempData["Message"] = "會員資料已成功更新！";
                return RedirectToAction("ProfilePage");
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        ModelState.AddModelError(validationError.PropertyName, $"❌ 欄位：{validationError.PropertyName} 錯誤：{validationError.ErrorMessage}");
                    }
                }
                return View(formMember);
            }
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        // GET: 忘記密碼
        public ActionResult ForgotPassword()
        {
            return View();
        }

        // POST: 驗證帳號 + Email
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string account, string email)
        {
            var member = db.Members.FirstOrDefault(m => m.Account == account && m.Email == email);
            if (member == null)
            {
                ViewBag.Message = "帳號或 Email 不正確";
                return View();
            }

            return RedirectToAction("ResetPassword", new { id = member.Id });

        }

        // GET: 重設密碼頁
        public ActionResult ResetPassword(int id)
        {
            ViewBag.MemberId = id;
            return View();
        }

        // POST: 寫入新密碼
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(int id, string newPassword)
        {
            var member = db.Members.Find(id);
            if (member != null)
            {
                member.Password = newPassword;
                db.SaveChanges();
                TempData["Message"] = "密碼重設成功，請重新登入";
            }

            return RedirectToAction("Login");
        }

        //後台管理用
        public ActionResult AdminList()
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin")
            {
                return RedirectToAction("Login");
            }

            var members = db.Members.OrderBy(m => m.Id).ToList();
            return View(members);
        }

        public ActionResult AdminEdit(int id)
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin")
            {
                return RedirectToAction("Login");
            }

            var member = db.Members.Find(id);
            if (member == null) return HttpNotFound();

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdminEdit(Member updated)
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin")
            {
                return RedirectToAction("Login");
            }

            var member = db.Members.Find(updated.Id);
            if (member == null) return HttpNotFound();

            member.Points = updated.Points;
            member.PointsExpiryDate = updated.PointsExpiryDate;

            member.Role = updated.Role;

            db.SaveChanges();

            TempData["Message"] = "會員資料已更新！";
            return RedirectToAction("AdminList");
        }

        // GET: 刪除會員確認頁
        public ActionResult AdminDelete(int id)
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin")
                return RedirectToAction("Login");

            var member = db.Members.Find(id);
            if (member == null) return HttpNotFound();
            return View(member);
        }

        // POST: 刪除會員
        [HttpPost, ActionName("AdminDelete")]
        [ValidateAntiForgeryToken]
        public ActionResult AdminDeleteConfirmed(int id)
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin")
                return RedirectToAction("Login");

            var member = db.Members.Find(id);
            if (member != null)
            {
                db.Members.Remove(member);
                db.SaveChanges();
            }

            TempData["Message"] = "會員已成功刪除";
            return RedirectToAction("AdminList");
        }
    }
}
