using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using _225051876_MIDTERN.Models;
using System.Net;
using System.Data.Entity;

namespace _225051876_MIDTERN.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        /// <summary>
        /// Hiển thị danh sách tất cả công thức nấu ăn trên trang chủ
        /// </summary>
        /// <returns>View chứa danh sách recipes</returns>
        public ActionResult Index()
        {
            // Load recipes cùng với category để tránh N+1 problem
            var recipes = db.Recipes.Include(r => r.Category).ToList();
            return View(recipes);
        }

        /// <summary>
        /// Hiển thị chi tiết một công thức nấu ăn
        /// </summary>
        /// <param name="id">ID của recipe</param>
        /// <returns>View chi tiết recipe</returns>
        public ActionResult RecipeDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Recipe recipe = db.Recipes.Include(r => r.Category)
                                      .FirstOrDefault(r => r.Id == id);
            if (recipe == null)
            {
                return HttpNotFound();
            }
            
            return View(recipe);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}