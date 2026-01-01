using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FLOWER.Models;
using System.Data.Entity;
using System.Net;

public class ORDERsController : Controller
{
    private FlowerContext db = new FlowerContext(); 


    // 🟢 前台：顯示訂製表單 (GET)
    [HttpGet]
    public ActionResult Make()
    {
        return View();
    }

    // 🟢 前台：提交訂製表單 (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Make(ORDER order, FormCollection form)
    {
        // 將多個 checkbox 勾選值合併為字串
        var selected = form.GetValues("CUSTOM_ITEMS");
        if (selected != null)
        {
            order.CUSTOM_ITEMS = string.Join(", ", selected);
        }

        if (ModelState.IsValid)
        {
            db.ORDERs.Add(order);
            db.SaveChanges();

            // ✅ 將填好的訂單傳給 ThankYou.cshtml
            TempData["OrderData"] = order;

            return RedirectToAction("ThankYou");
        }

        // 若驗證失敗則回表單
        return View(order);
    }



    // GET: ORDERs/Edit/5
    public ActionResult Edit(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }
        ORDER oRDER = db.ORDERs.Find(id);
        if (oRDER == null)
        {
            return HttpNotFound();
        }
        return View(oRDER);
    }

    // POST: ORDERs/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(ORDER order, FormCollection form)
    {
        // ✅ 讀取勾選的 Checkbox 值，true,false 表示被勾選
        var isClosed = form["IsClosed"];
        order.CloseCode = (isClosed == "true,false") ? "Y" : null;

        if (ModelState.IsValid)
        {
            db.Entry(order).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Order_backend");
        }
        return View(order);
    }


    // GET: ORDERs/Delete/5
    public ActionResult Delete(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }
        ORDER oRDER = db.ORDERs.Find(id);
        if (oRDER == null)
        {
            return HttpNotFound();
        }
        return View(oRDER);
    }

    // POST: ORDERs/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(int id)
    {
        ORDER oRDER = db.ORDERs.Find(id);
        db.ORDERs.Remove(oRDER);
        db.SaveChanges();
        return RedirectToAction("Order_backend");
    }


    // 🌸 前台：感謝畫面
    public ActionResult ThankYou()
    {
        return View();
    }

    // 🔐 後台：管理者查詢所有訂單    public ActionResult Order_backend()
    public ActionResult Order_backend(string status)
    {
        var orders = db.ORDERs.AsQueryable();

        // 條件篩選
        if (status == "Y")
        {
            // 已結案
            orders = orders.Where(o => o.CloseCode == "Y");
        }
        else if (status == "N")
        {
            // 未結案（空白或非 Y）
            orders = orders.Where(o => o.CloseCode != "Y" || o.CloseCode == null);
        }

        ViewBag.CurrentStatus = status ?? "";
        return View(orders.ToList());
    }



    public ActionResult ToggleCloseCode(int id)
    {
        var order = db.ORDERs.Find(id);
        if (order == null)
            return HttpNotFound();

        // 切換狀態
        order.CloseCode = (order.CloseCode == "Y") ? null : "Y";

        db.Entry(order).State = EntityState.Modified;
        db.SaveChanges();

        return RedirectToAction("Order_backend");
    }


}