using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using WebBanMeoOnline.Models;
using WebBanMeoOnline.Models.EF;

namespace WebBanMeoOnline.Areas.Admin.Controllers
{
    public class ProductCategoryController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: Admin/ProductCategory
        public ActionResult Index(string Searchtext, int? page)
        {
            var pageNumber = page ?? 1;  // Số trang hiện tại, mặc định là 1
            var pageSize = 10;           // Số bản ghi trên mỗi trang

            var items = db.ProductCategories.AsQueryable(); // Truy vấn danh mục sản phẩm

            // Nếu có từ khóa tìm kiếm thì lọc dữ liệu
            if (!string.IsNullOrEmpty(Searchtext))
            {
                items = items.Where(x => x.Title.Contains(Searchtext));
            }

            // Sắp xếp theo ngày tạo và phân trang
            var pagedItems = items.OrderByDescending(x => x.CreatedDate)
                                  .ToPagedList(pageNumber, pageSize);

            return View(pagedItems); // Truyền dữ liệu phân trang vào View
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(ProductCategory model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedDate = DateTime.Now;

                model.ModifiedDate = DateTime.Now;
                model.Alias = WebBanMeoOnline.Models.Common.Filter.FilterChar(model.Title);
                db.ProductCategories.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult Add()
        {
            return View();

        }

        public ActionResult Edit(int id)
        {
            var item = db.ProductCategories.Find(id);

            return View(item);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductCategory model)
        {
            if (ModelState.IsValid)
            {
                db.ProductCategories.Attach(model);

                model.ModifiedDate = DateTime.Now;
                model.Alias = WebBanMeoOnline.Models.Common.Filter.FilterChar(model.Title);

                db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

       
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = db.ProductCategories.Find(id);
            if ((item != null))
            {

                db.ProductCategories.Remove(item);
                db.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        [HttpPost]
        public ActionResult DeleteAll(string ids)
        {
            if (!string.IsNullOrEmpty(ids))
            {
                var items = ids.Split(',');
                if (items != null && items.Any())
                {
                    foreach (var item in items)
                    {
                        var obj = db.ProductCategories.Find(Convert.ToInt32(item));
                        db.ProductCategories.Remove(obj);
                        db.SaveChanges();
                    }
                }
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}