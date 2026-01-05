using Liquorstore2.DAL;
using Liquorstore2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Liquorstore2.Controllers
{
    public class HomeController : Controller
    {
        AppDbContext _db;
        public HomeController(AppDbContext context)
        {
            _db = context;
        }
        public IActionResult Index()
        {
            List<Bottle> bottles = _db.Bottles.Include(p => p.Images).ToList();

            return View(bottles);
        }

        public IActionResult Detail(int? id)
        {
            if (id == null) return View("Error");
            var product = _db.Bottles
                .Include(p => p.Reviews.Where(x => !x.IsDeleted))
                .Include(p => p.Images)
                .FirstOrDefault(p => p.Id == id);

            return View(product);
        }
    }
}
