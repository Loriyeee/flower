using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;
using System.IO;

namespace FLOWER.Controllers
{
    public class WorksController : Controller
    {
        private readonly FlowerContext db = new FlowerContext();

        // ✅ 共用：準備類別下拉選單
        private void PrepareCategoryList(string selected = null)
        {
            var categories = new[] { "花束", "香包", "聖誕樹", "皮革包", "其他作品" };
            ViewBag.CategoryList = new SelectList(categories, selected);
        }

        // ✅ 作品集分享牆
        public ActionResult Share(string category, string sort = "time")
        {
            var works = db.Works.AsQueryable();
            if (!string.IsNullOrWhiteSpace(category)) works = works.Where(w => w.Category == category);

            if (string.Equals(sort, "rate", StringComparison.OrdinalIgnoreCase))
                works = works.OrderByDescending(w => w.Rating);
            else
                works = works.OrderByDescending(w => w.CreateTime);

            PrepareCategoryList(category);
            ViewBag.Sort = sort;
            ViewBag.Category = category;
            return View(works.ToList());
        }

        // ✅ 顯示新增表單
        public ActionResult Write()
        {
            PrepareCategoryList();
            return View(new Work());
        }

        // ✅ 接收新增表單
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Write(Work work, HttpPostedFileBase upload)
        {
            work.CreateTime = DateTime.Now;
            work.Rating = 0;

            if (upload != null && upload.ContentLength > 0)
            {
                try
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(upload.FileName);
                    string folderVirtual = "~/images/works/";
                    string folderPhysical = Server.MapPath(folderVirtual);
                    if (!Directory.Exists(folderPhysical)) Directory.CreateDirectory(folderPhysical);
                    upload.SaveAs(Path.Combine(folderPhysical, fileName));
                    work.ImagePath = Url.Content(folderVirtual + fileName);
                }
                catch { }
            }

            if (!string.IsNullOrEmpty(work.Title) && !string.IsNullOrEmpty(work.Content))
            {
                try
                {
                    db.Works.Add(work);
                    db.Configuration.ValidateOnSaveEnabled = false;
                    db.SaveChanges();
                    db.Configuration.ValidateOnSaveEnabled = true;
                    TempData["Msg"] = "作品分享成功！🎨";
                    return RedirectToAction("Share");
                }
                catch (Exception ex) { TempData["Error"] = "存檔失敗：" + ex.Message; }
            }
            PrepareCategoryList(work.Category);
            return View(work);
        }

        // ❤️ 支援 AJAX 的點讚功能 (回傳 JSON)
        [HttpPost]
        public ActionResult Like(int id)
        {
            var work = db.Works.Find(id);
            if (work != null)
            {
                work.Rating = work.Rating + 1;
                db.Configuration.ValidateOnSaveEnabled = false;
                db.SaveChanges();
                db.Configuration.ValidateOnSaveEnabled = true;

                return Json(new { success = true, newCount = work.Rating });
            }
            return Json(new { success = false });
        }

        // 🗑️ 管理員刪除
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin") return RedirectToAction("Share");
            var work = db.Works.Find(id);
            if (work != null)
            {
                if (!string.IsNullOrEmpty(work.ImagePath))
                {
                    string fullPath = Server.MapPath(work.ImagePath);
                    if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
                }
                db.Works.Remove(work);
                db.SaveChanges();
                TempData["Msg"] = "作品已成功刪除！🗑️";
            }
            return RedirectToAction("Share");
        }

        protected override void Dispose(bool disposing) { if (disposing) db.Dispose(); base.Dispose(disposing); }
    }
}