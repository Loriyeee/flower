using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;

namespace FLOWER.Controllers
{
    public class CommentsController : Controller
    {
        private FlowerContext db = new FlowerContext();

        // 顯示留言表單
        public ActionResult Write()
        {
            return View();
        }

        // 寫入留言（含圖片上傳）
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Write(Comment comment, HttpPostedFileBase uploadImage)
        {
            if (ModelState.IsValid)
            {
                comment.CreateTime = DateTime.Now;

                if (uploadImage != null && uploadImage.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(uploadImage.FileName);
                    string savePath = Path.Combine(Server.MapPath("~/Images/Comment"), fileName);
                    uploadImage.SaveAs(savePath);
                    comment.ImagePath = "/Images/Comment/" + fileName;
                }

                db.Comments.Add(comment);
                db.SaveChanges();
                return RedirectToAction("List");
            }

            return View(comment);
        }

        // 留言列表（前台顯示）
        public ActionResult List(string category)
        {
            var query = db.Comments.AsQueryable();

            // 加入分類篩選條件
            if (!string.IsNullOrEmpty(category) && category != "全部")
            {
                query = query.Where(c => c.Category == category);
            }

            // 丟出所有留言分類給 View 使用
            var categories = db.Comments
                               .Select(c => c.Category)
                               .Distinct()
                               .OrderBy(c => c)
                               .ToList();
            categories.Insert(0, "全部");

            ViewBag.Categories = new SelectList(categories, category);  // 第二個參數是預設選中值
            var data = query.OrderByDescending(c => c.CreateTime).ToList();
            return View(data);
        }


        // 管理者回覆（由前台留言列表按下回覆按鈕進入）
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reply(int id, string replyText)
        {
            var comment = db.Comments.Find(id);
            if (comment != null)
            {
                comment.Reply = replyText;
                comment.ReplyTime = DateTime.Now;
                db.SaveChanges();
            }

            return RedirectToAction("List");
        }

        //後端留言版管理
        public ActionResult BackendList()
        {
            var data = db.Comments.OrderByDescending(c => c.CreateTime).ToList();
            return View(data);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Comment comment = db.Comments.Find(id);
            if (comment == null)
            {
                return HttpNotFound();
            }

            return View(comment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Comment comment = db.Comments.Find(id);
            db.Comments.Remove(comment);
            db.SaveChanges();
            return RedirectToAction("BackendList");
        }



    }
}
