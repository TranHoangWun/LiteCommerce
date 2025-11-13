using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace SV22T1080069.Admin.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Delete(int id = 0)
        {
            return View();
        }
        public IActionResult Details(int id = 0)
        {
            return View();
        }
        public IActionResult EditDetail(int id = 0)
        {
            return View();
        }
        public IActionResult DeleteDetail(int id, int ProductId)
        {
            return View();
        }
        public IActionResult RemoveFromCard(int id = 0)
        {
            return View();
        }
        public IActionResult Shipping(int id = 0)
        {
            return View();
        }
    }
}
/*
  public int Sum(int id)      // tham số sau ?id=  | & | /id
        {
            return 14 * 2 + id;
        }
 */