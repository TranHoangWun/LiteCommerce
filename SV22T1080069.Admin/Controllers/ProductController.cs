using Microsoft.AspNetCore.Mvc;

namespace SV22T1080069.Admin.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View("Edit");
        }
        public IActionResult Edit(int id = 0 )
        {
            return View();
        }
        public IActionResult Delete(int id = 0)
        {
            return View();
        }
        public IActionResult Photo(int id, string method = "", int PhotoId = 0)
        {
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung ảnh cho mặt hàng";
                    return View();
                case "edit":
                    ViewBag.Title = "Cập nhật ảnh cho mặt hàng";
                    return View();
                case "delete":
                    // TODO: Xóa ảnh - xóa trực tiếp, không cần confirm 
                    return RedirectToAction("Edit", new {id = id });
                default:
                    return RedirectToAction("Index");
            }
           
        }
        public IActionResult Attribute(int id, string method, int AttributeId)
        {
            return View();
        }
    }
}
