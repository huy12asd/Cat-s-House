using CKFinder.Settings;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanMeoOnline.Models;
using WebBanMeoOnline.Models.EF;

namespace WebBanMeoOnline.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class ProductsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: Admin/Products
        public ActionResult Index(int? page)
        {
            IEnumerable<Product> items = db.Products.OrderByDescending(x => x.Id);
            var pageSize = 5;
            if (page == null)
            {
                page = 1;
            }
            var pageIndex = page.HasValue ? Convert.ToInt32(page) : 1;
            items = items.ToPagedList(pageIndex, pageSize);
            ViewBag.PageSize = pageSize;
            ViewBag.Page = page;
            
            return View(items);
        }

        public ActionResult Add()
        {
            ViewBag.ProductCategory = new SelectList(db.ProductCategories.ToList(),"Id","Title");
            return View();

        }
        public ActionResult Edit(int id)
        {
            ViewBag.ProductCategory = new SelectList(db.ProductCategories.ToList(), "Id", "Title");
            //var item = db.Products.Find(id);
            var item = db.Products.Include("ProductImage").FirstOrDefault(x => x.Id == id);

            //lấy danh sách ảnh
            var images = db.ProductImages.Where(x => x.ProductId == id).ToList();
            ViewBag.Images = images;
            return View(item);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product model)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Products.Find(model.Id);
                if (existing == null) return HttpNotFound();

                // Cập nhật thủ công các field cần thiết
                existing.Title = model.Title;
                existing.SeoTitle = string.IsNullOrEmpty(model.SeoTitle) ? model.Title : model.SeoTitle;
                existing.Alias = WebBanMeoOnline.Models.Common.Filter.FilterChar(model.Title);
                existing.IsActive = model.IsActive;
                existing.IsHome = model.IsHome;
                existing.IsHot = model.IsHot;
                existing.IsSale = model.IsSale;
                existing.Price = model.Price;
                existing.PriceSale = model.PriceSale;
                existing.Quantity = model.Quantity;
                existing.ModifiedDate = DateTime.Now;
                existing.Description = model.Description;
                existing.Detail = model.Detail;
                existing.Image = model.Image;


                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ProductCategory = new SelectList(db.ProductCategories.ToList(), "Id", "Title");
            return View(model);
        }


        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = db.Products.Find(id);
            if ((item != null))
            {

                db.Products.Remove(item);
                db.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(Product model,List<string> Images , List<int> rDefault)
        {
            if (ModelState.IsValid) {

                if(Images!=null && Images.Count > 0)
                {
                    for (int i = 0; i < Images.Count; i++)
                    {
                        if(i+1 == rDefault[0])
                        {
                            model.ProductImage.Add(new ProductImage {
                                ProductId = model.Id,
                                Image = Images[i],
                                IsDefault = true
                            });
                        }
                        else
                        {
                            model.ProductImage.Add(new ProductImage
                            {
                                ProductId = model.Id,
                                Image = Images[i],
                                IsDefault = false
                            });
                        }
                    }

                }
                model.CreatedDate = DateTime.Now;
                model.ModifiedDate = DateTime.Now;
                if (string.IsNullOrEmpty(model.SeoTitle))
                {
                    model.SeoTitle = model.Title;   
                }
                    if (string.IsNullOrEmpty(model.Alias))
                model.Alias = WebBanMeoOnline.Models.Common.Filter.FilterChar(model.Title);
                db.Products.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ProductCategory = new SelectList(db.Products.ToList(), "Id", "Title");
            return View(model);
        }

        
    }
}