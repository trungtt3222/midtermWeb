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
    /// Controller quản lý CRUD operations cho Recipes
    /// Chỉ Admin mới có thể truy cập
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class RecipesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        /// <summary>
        /// Hiển thị danh sách tất cả recipes
        /// </summary>
        /// <returns>View danh sách recipes</returns>
        public ActionResult Index()
        {
            var recipes = db.Recipes.Include(r => r.Category);
            return View(recipes.ToList());
        }

        /// <summary>
        /// Hiển thị chi tiết một recipe
        /// </summary>
        /// <param name="id">ID của recipe</param>
        /// <returns>View chi tiết recipe</returns>
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Recipe recipe = db.Recipes.Find(id);
            if (recipe == null)
            {
                return HttpNotFound();
            }
            return View(recipe);
        }

        /// <summary>
        /// Hiển thị form tạo mới recipe
        /// </summary>
        /// <returns>View form tạo mới</returns>
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name");
            return View();
        }

        /// <summary>
        /// Xử lý tạo mới recipe
        /// </summary>
        /// <param name="recipe">Recipe object từ form</param>
        /// <returns>Redirect về Index nếu thành công</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Title,Description,TimeNeeded,Ingredients,Steps,ImageUrl,CategoryId")] Recipe recipe)
        {
            if (ModelState.IsValid)
            {
                db.Recipes.Add(recipe);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", recipe.CategoryId);
            return View(recipe);
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa recipe
        /// </summary>
        /// <param name="id">ID của recipe</param>
        /// <returns>View form chỉnh sửa</returns>
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Recipe recipe = db.Recipes.Find(id);
            if (recipe == null)
            {
                return HttpNotFound();
            }
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", recipe.CategoryId);
            return View(recipe);
        }

        /// <summary>
        /// Xử lý cập nhật recipe
        /// </summary>
        /// <param name="recipe">Recipe object từ form</param>
        /// <returns>Redirect về Index nếu thành công</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,Description,TimeNeeded,Ingredients,Steps,ImageUrl,CategoryId")] Recipe recipe)
        {
            if (ModelState.IsValid)
            {
                db.Entry(recipe).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", recipe.CategoryId);
            return View(recipe);
        }

        /// <summary>
        /// Hiển thị form xác nhận xóa recipe
        /// </summary>
        /// <param name="id">ID của recipe</param>
        /// <returns>View xác nhận xóa</returns>
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Recipe recipe = db.Recipes.Find(id);
            if (recipe == null)
            {
                return HttpNotFound();
            }
            return View(recipe);
        }

        /// <summary>
        /// Xử lý xóa recipe
        /// </summary>
        /// <param name="id">ID của recipe</param>
        /// <returns>Redirect về Index</returns>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Recipe recipe = db.Recipes.Find(id);
            db.Recipes.Remove(recipe);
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
