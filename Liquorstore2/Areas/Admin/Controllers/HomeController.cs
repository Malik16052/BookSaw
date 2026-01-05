using Liquorstore2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace Liquorstore2.Areas.Admin.Home
{
    [Area("Admin")]
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

       

       
    }
}
