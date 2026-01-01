using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;

namespace FLOWER.Controllers
{
    public class CommentController : Controller
    {
        private FlowerContext db = new FlowerContext();

        // 🔹 留言牆頁面（原 Index → 改名為 MessageWall）
        public ActionResult MessageWall(string category, string sort = "time")
        {
            var comments = db.Comments.AsQueryable();

            // 篩選分類（可選）
            if (!string.IsNullOrEmpty(category))
            {
                comments = comments.Where(c => c.Category == category);
            }

            // 排序條件
            if (sort == "rate")
            {
                comments = comments.OrderByDescending(c => c.Rating);
            }
            else
            {
                comments = comments.OrderByDescending(c => c.CreateTime);
            }

            return View("MessageWall", comments.ToList());
        }

        // 🔹 顯示留言表單頁（原 Create → 改名為 Write）
        public ActionResult Write()
        {
            return View();
        }

        // 🔹 接收留言表單（含圖片上傳）
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Write(Comment comment, HttpPostedFileBase upload)
        {
            if (ModelState.IsValid)
            {
                comment.CreateTime = DateTime.Now;

                // ✅ 圖片處理：儲存至指定資料夾
                if (upload != null && upload.ContentLength > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(upload.FileName);
                    string savePath = Server.MapPath("~/Images/comment/" + fileName);
                    upload.SaveAs(savePath);
                    comment.ImagePath = "/Content/comment/" + fileName;
                }

                db.Comments.Add(comment);
                db.SaveChanges();

                TempData["Msg"] = "留言成功！🌸";
                return RedirectToAction("MessageWall");
            }

            return View(comment);
        }
    }
}
