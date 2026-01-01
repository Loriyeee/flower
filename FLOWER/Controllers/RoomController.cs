using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

public class RoomController : Controller
{
    private static Dictionary<string, bool> RoomStatus = new Dictionary<string, bool>();
    private static List<UserLoc> UserLocations = new List<UserLoc>();

    public class UserLoc
    {
        public string RoomId { get; set; }
        public string TableNo { get; set; }
        public string UserName { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public bool IsTeacher { get; set; }
        public DateTime UpdateTime { get; set; }
    }

    public ActionResult Index() { return View(); }

    [HttpPost]
    public JsonResult JoinRoom(string roomId, string tableNo, string userName, double lat, double lng)
    {
        try
        {
            // --- 後端防呆判斷 ---
            if (string.IsNullOrWhiteSpace(roomId) || string.IsNullOrWhiteSpace(tableNo) || string.IsNullOrWhiteSpace(userName))
            {
                return Json(new { success = false, message = "房間代碼、桌號與姓名皆不可空白！" });
            }

            UserLocations.RemoveAll(u => u.UpdateTime < DateTime.Now.AddHours(-1));

            if (RoomStatus.ContainsKey(roomId) && RoomStatus[roomId])
            {
                return Json(new { success = false, message = "此房間點名已結束。" });
            }

            var currentTeacher = UserLocations.FirstOrDefault(u => u.RoomId == roomId && u.IsTeacher);
            bool isTeacher = false;

            if (currentTeacher == null)
            {
                isTeacher = true;
                if (!RoomStatus.ContainsKey(roomId)) RoomStatus[roomId] = false;
            }
            else if (currentTeacher.UserName == userName)
            {
                isTeacher = true;
            }

            UserLocations.RemoveAll(u => u.RoomId == roomId && u.UserName == userName);
            UserLocations.Add(new UserLoc
            {
                RoomId = roomId,
                TableNo = tableNo,
                UserName = userName,
                Lat = lat,
                Lng = lng,
                IsTeacher = isTeacher,
                UpdateTime = DateTime.Now
            });

            return Json(new { success = true, isTeacher = isTeacher });
        }
        catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
    }

    [HttpPost]
    public JsonResult CloseRoom(string roomId)
    {
        if (string.IsNullOrEmpty(roomId)) return Json(new { success = false });
        if (RoomStatus.ContainsKey(roomId))
        {
            RoomStatus[roomId] = true;
            return Json(new { success = true });
        }
        return Json(new { success = false });
    }

    public JsonResult GetStatus(string roomId, string userName)
    {
        bool isClosed = RoomStatus.ContainsKey(roomId) && RoomStatus[roomId];
        var roomMembers = UserLocations.Where(u => u.RoomId == roomId).ToList();
        var teacher = roomMembers.FirstOrDefault(u => u.IsTeacher);

        var result = roomMembers.Select(u => {
            double dist = (teacher != null) ? CalculateDistance(teacher.Lat, teacher.Lng, u.Lat, u.Lng) : 0;
            return new
            {
                u.TableNo,
                u.UserName,
                u.IsTeacher,
                Distance = Math.Round(dist, 1),
                IsSuccess = dist <= 50,
                Time = u.UpdateTime.ToString("HH:mm:ss")
            };
        }).OrderBy(u => u.TableNo).ToList();

        return Json(new { members = result, isClosed = isClosed }, JsonRequestBehavior.AllowGet);
    }

    private double CalculateDistance(double lat1, double lng1, double lat2, double lng2)
    {
        var R = 6371e3;
        var phi1 = lat1 * Math.PI / 180; var phi2 = lat2 * Math.PI / 180;
        var dPhi = (lat2 - lat1) * Math.PI / 180; var dLambda = (lng2 - lng1) * Math.PI / 180;
        var a = Math.Sin(dPhi / 2) * Math.Sin(dPhi / 2) + Math.Cos(phi1) * Math.Cos(phi2) * Math.Sin(dLambda / 2) * Math.Sin(dLambda / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}