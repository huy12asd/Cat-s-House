using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanMeoOnline.Models;
using WebBanMeoOnline.Models.EF;


namespace WebBanMeoOnline.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private ApplicationDbContext _db = new ApplicationDbContext();
        // GET: Review
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult LichSuDonHang()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = _db.Users.FirstOrDefault(x => x.UserName == User.Identity.Name);
                if (user != null)
                {
                    var items = _db.Orders.Where(x => x.CustmerId == user.Id).ToList();
                    return PartialView(items);
                }
            }

            return PartialView();
        }

    }
}