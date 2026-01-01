using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;
using PagedList;


namespace FLOWER.Controllers
{
    public class STOREsController : Controller
    {
        private FlowerContext db = new FlowerContext();

        // ✅ Index：後台列表，支援搜尋、排序、分頁
        public ActionResult Index(string searchString, string sortOrder, int? page)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParam = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.CurrentFilter = searchString;

            var stores = db.STOREs.AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                stores = stores.Where(s => s.NAME.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    stores = stores.OrderByDescending(s => s.NAME);
                    break;
                default:
                    stores = stores.OrderBy(s => s.NAME);
                    break;
            }

            int pageSize = 10;
            int pageNumber = (page ?? 1);
            return View(stores.ToPagedList(pageNumber, pageSize));
        }

        // ✅ ITEM：前台展示頁，三個一排圖片
        public ActionResult ITEM()
        {
            var list = db.STOREs
                         .Where(s => s.IsAvailable == true)
                         .OrderByDescending(s => s.CreatedAt)  // ← 回原本依新增時間排序
                         .ToList();

            return View(list);
        }

        // ✅ Details
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            STORE sTORE = db.STOREs.Find(id);
            if (sTORE == null)
                return HttpNotFound();

            return View(sTORE);
        }

        // ✅ Create（自動補 CreatedAt）
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,NAME,SNAME,PICNAME,PRICE,MARK,MARK2,MARK3,QTY,COST,IsAvailable")] STORE sTORE)
        {
            if (ModelState.IsValid)
            {
                sTORE.CreatedAt = DateTime.Now;
                db.STOREs.Add(sTORE);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sTORE);
        }

        // ✅ Edit（保留原始 CreatedAt）
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            STORE sTORE = db.STOREs.Find(id);
            if (sTORE == null)
                return HttpNotFound();

            return View(sTORE);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,NAME,SNAME,PICNAME,PRICE,MARK,MARK2,MARK3,QTY,COST,IsAvailable")] STORE sTORE)
        {
            if (ModelState.IsValid)
            {
                var original = db.STOREs.Find(sTORE.ID);
                if (original == null)
                    return HttpNotFound();

                // 保留原始 CreatedAt
                original.NAME = sTORE.NAME;
                original.SNAME = sTORE.SNAME;
                original.PICNAME = sTORE.PICNAME;
                original.PRICE = sTORE.PRICE;
                original.MARK = sTORE.MARK;
                original.MARK2 = sTORE.MARK2;
                original.MARK3 = sTORE.MARK3;
                original.QTY = sTORE.QTY;
                original.COST = sTORE.COST;
                original.IsAvailable = sTORE.IsAvailable;
                
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sTORE);
        }

        // ✅ Delete
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            STORE sTORE = db.STOREs.Find(id);
            if (sTORE == null)
                return HttpNotFound();

            return View(sTORE);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            STORE sTORE = db.STOREs.Find(id);
            db.STOREs.Remove(sTORE);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult AddToCart(int id)
        {
            var member = Session["member"] as Member;
            if (member == null)
            {
                return RedirectToAction("Login", "Members");
            }

            var product = db.STOREs.Find(id);
            if (product == null)
                return HttpNotFound();

            List<CartItem> cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();

            var existingItem = cart.FirstOrDefault(c => c.ProductID == id);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductID = product.ID,
                    ProductName = product.NAME,
                    ProductSpec = product.SNAME,
                    ImageName = product.PICNAME,
                    Price = product.PRICE,
                    Quantity = 1
                });
            }

            Session["Cart"] = cart;
            return RedirectToAction("Cart");
        }


        // 購物車（需登入）
        public ActionResult Cart()
        {
            if (Session["member"] == null)
                return RedirectToAction("Login", "Members");

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            return View(cart);
        }

        // 修改購物車數量
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int qty)
        {
            var cart = Session["Cart"] as List<CartItem>;
            var item = cart?.FirstOrDefault(c => c.ProductID == id);
            if (item != null && qty > 0)
            {
                item.Quantity = qty;
            }

            Session["Cart"] = cart;
            return RedirectToAction("Cart");
        }

        // 移除購物車商品
        public ActionResult RemoveFromCart(int id)
        {
            var cart = Session["Cart"] as List<CartItem>;
            var item = cart?.FirstOrDefault(c => c.ProductID == id);
            if (item != null)
            {
                cart.Remove(item);
            }

            Session["Cart"] = cart;
            return RedirectToAction("Cart");
        }

        public ActionResult Checkout()
        {
            var member = Session["member"] as Member;
            if (member == null)
            {
                return RedirectToAction("Login", "Members");
            }

            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "購物車為空，無法結帳！";
                return RedirectToAction("Cart");
            }

            // 🔁 重新從資料庫抓會員最新點數
            var dbMember = db.Members.Find(member.Id);
            if (dbMember == null)
            {
                TempData["Message"] = "會員資料錯誤，請重新登入。";
                return RedirectToAction("Login", "Members");
            }

            ViewBag.MemberPoints = dbMember.Points;
            ViewBag.Total = cart.Sum(c => c.Price * c.Quantity);
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckoutConfirmed(int usedPoints)
        {
            var member = Session["member"] as Member;
            if (member == null)
            {
                return RedirectToAction("Login", "Members");
            }

            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "購物車為空，無法結帳！";
                return RedirectToAction("Cart");
            }

            var dbMember = db.Members.Find(member.Id);
            if (dbMember == null)
            {
                TempData["Message"] = "找不到會員資料！";
                return RedirectToAction("Cart");
            }

            // 計算原始總金額
            decimal totalAmount = cart.Sum(c => c.Price * c.Quantity);

            // 限制使用點數不可超過「會員可用點數」與「訂單總金額」
            usedPoints = Math.Min(usedPoints, dbMember.Points);              // 不可超過會員現有點數
            usedPoints = Math.Min(usedPoints, (int)totalAmount);             // 不可超過總金額

            // 折抵後金額
            decimal finalAmount = totalAmount - usedPoints;

            // 建立訂單資料
            var order = new CartOrder
            {
                MemberId = member.Id,
                OrderDate = DateTime.Now,
                UsedPoints = usedPoints,
                TotalAmount = finalAmount,
                OrderStatus = "待付款",
                Remark = "請匯款至：玉山銀行(代號808) 123456789 戶名：森織花坊",
                Items = cart.Select(c => new CartOrderItem
                {
                    ProductId = c.ProductID,
                    ProductName = c.ProductName,
                    ProductSpec = c.ProductSpec,
                    Price = c.Price,
                    Quantity = c.Quantity
                }).ToList()
            };

            // ✅ 扣掉用掉的點數
            dbMember.Points -= usedPoints;

            db.CartOrders.Add(order);
            db.SaveChanges();

            // 清空購物車
            Session["Cart"] = new List<CartItem>();

            TempData["Message"] = $"✅ 訂單已成立！使用 {usedPoints} 點折抵 NT$ {usedPoints}。\n請匯款至：玉山銀行(代號808) 123456789 戶名：森織花坊";
            return RedirectToAction("OrderResult", new { id = order.Id });
        }



        // 顯示單筆訂單明細
        public ActionResult OrderResult(int id)
        {
            var order = db.CartOrders
                          .Include("Items")
                          .Include("Member")
                          .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }

        // 後台：訂單清單管理
        public ActionResult OrderAdminList(string status)
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin")
            {
                return RedirectToAction("Login", "Members");
            }

            var orders = db.CartOrders
                .Include("Member")
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            if (!string.IsNullOrEmpty(status))
            {
                orders = orders.Where(o => o.OrderStatus == status).ToList();
            }

            return View(orders);
        }

        // 後台：訂單明細
        public ActionResult OrderAdminDetail(int id)
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin")
            {
                return RedirectToAction("Login", "Members");
            }

            var order = db.CartOrders
                .Include("Items")
                .Include("Member")
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        // 後台：修改訂單狀態
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateOrderStatus(int id, string newStatus)
        {
            var user = Session["member"] as Member;
            if (user == null || user.Role != "Admin")
            {
                return RedirectToAction("Login", "Members");
            }

            var order = db.CartOrders
                  .Include("Member")  // 要包含 Member 才能更新點數
                  .FirstOrDefault(o => o.Id == id);

            if (order == null) return HttpNotFound();

            // 檢查是否從「非已付款」變更為「已付款」
            bool wasNotPaid = order.OrderStatus != "已付款";

            order.OrderStatus = newStatus;

            if (newStatus == "已付款" && wasNotPaid)
            {
                // 發送點數邏輯（每 100 元送 1 點）
                int bonusPoints = (int)(order.TotalAmount / 100);
                if (order.Member != null && bonusPoints > 0)
                {
                    order.Member.Points += bonusPoints;
                }
            }
            
            db.SaveChanges();

            TempData["Message"] = "✅ 訂單狀態已更新！";
            return RedirectToAction("OrderAdminList");
        }

        public ActionResult OrderList()
        {
            var member = Session["member"] as Member;
            if (member == null)
                return RedirectToAction("Login", "Members");

            var orders = db.CartOrders
                           .Where(o => o.MemberId == member.Id)
                           .OrderByDescending(o => o.OrderDate)
                           .ToList();

            return View(orders);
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