using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FLOWER.Controllers // 🚀 只要確保這行有加，且名稱跟其他 Controller 一樣
{
    public class DreamController : Controller
    {
        private readonly string _uploadFolder = "~/images/dream";

        // 1. 繪圖入口頁
        public ActionResult Index()
        {
            ViewBag.Message = "歡迎來到塗鴉繪圖";
            return View();
        }

        // 2. 儲存畫布圖片 (優化 LINE 分享支援)
        [HttpPost]
        public ActionResult SaveImage(string imageBase64)
        {
            try
            {
                if (string.IsNullOrEmpty(imageBase64))
                    return Json(new { success = false, message = "圖片資料為空" });

                // 解析 Base64
                var base64Data = imageBase64.Substring(imageBase64.IndexOf(",") + 1);
                byte[] bytes = Convert.FromBase64String(base64Data);

                // 確保資料夾存在
                string folderPath = Server.MapPath(_uploadFolder);
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // 產生檔名
                string filename = $"draw_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString().Substring(0, 5)}.png";
                string filePath = Path.Combine(folderPath, filename);

                // 存檔
                System.IO.File.WriteAllBytes(filePath, bytes);

                // 【關鍵修正】為了 LINE 分享，必須回傳包含 Domain 的絕對路徑
                // 如果是在 Gallery 觀看，可以使用相對路徑；但分享給別人必須是絕對網址
                string absoluteUrl = Url.Content(_uploadFolder + "/" + filename);
                if (Request.Url != null)
                {
                    absoluteUrl = Request.Url.GetLeftPart(UriPartial.Authority) + absoluteUrl;
                }

                return Json(new { success = true, url = absoluteUrl });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // 3. 作品牆 (加入排序)
        public ActionResult Gallery()
        {
            string folderPath = Server.MapPath(_uploadFolder);
            if (!Directory.Exists(folderPath))
                return View(new string[0]);

            // 取得檔案並按建立日期排序（最新在前）
            var files = new DirectoryInfo(folderPath)
                .GetFiles("*.png")
                .OrderByDescending(f => f.CreationTime)
                .Select(f => "/images/dream/" + f.Name)
                .ToArray();

            ViewBag.IsAdmin = true;
            return View(files);
        }

        // 4. 【新增】刪除功能
        [HttpPost]
        public ActionResult DeleteImage(string imageUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(imageUrl))
                    return Json(new { success = false, message = "無效的路徑" });

                // 安全檢查：只允許刪除指定資料夾內的檔案，防止惡意刪除系統檔案
                string fileName = Path.GetFileName(imageUrl);
                string serverPath = Path.Combine(Server.MapPath(_uploadFolder), fileName);

                if (System.IO.File.Exists(serverPath))
                {
                    System.IO.File.Delete(serverPath);
                    return Json(new { success = true });
                }

                return Json(new { success = false, message = "檔案不存在" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}