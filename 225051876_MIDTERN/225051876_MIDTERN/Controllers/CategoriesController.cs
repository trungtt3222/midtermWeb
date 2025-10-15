using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using _225051876_MIDTERN.Models;

namespace _225051876_MIDTERN.Controllers
{
    /// <summary>
    /// Controller quản lý CRUD operations cho Categories
    /// Chỉ Admin mới có thể truy cập
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        /// <summary>
        /// Hiển thị danh sách tất cả categories
        /// </summary>
        /// <returns>View danh sách categories</returns>
        public ActionResult Index()
        {
            return View(db.Categories.ToList());
        }

        /// <summary>
        /// Hiển thị chi tiết một category
        /// </summary>
        /// <param name="id">ID của category</param>
        /// <returns>View chi tiết category</returns>
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        /// <summary>
        /// Hiển thị form tạo mới category
        /// </summary>
        /// <returns>View form tạo mới</returns>
        public ActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Xử lý tạo mới category
        /// </summary>
        /// <param name="category">Category object từ form</param>
        /// <returns>Redirect về Index nếu thành công</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name")] Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(category);
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa category
        /// </summary>
        /// <param name="id">ID của category</param>
        /// <returns>View form chỉnh sửa</returns>
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        /// <summary>
        /// Xử lý cập nhật category
        /// </summary>
        /// <param name="category">Category object từ form</param>
        /// <returns>Redirect về Index nếu thành công</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name")] Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }

        /// <summary>
        /// Hiển thị form xác nhận xóa category
        /// </summary>
        /// <param name="id">ID của category</param>
        /// <returns>View xác nhận xóa</returns>
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        /// <summary>
        /// Xử lý xóa category
        /// </summary>
        /// <param name="id">ID của category</param>
        /// <returns>Redirect về Index</returns>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Category category = db.Categories.Find(id);
            db.Categories.Remove(category);
            db.SaveChanges();
            return RedirectToAction("Index");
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
