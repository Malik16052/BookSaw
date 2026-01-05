using Liquorstore2.Areas.Admin.ViewModels.Bottle;
using Liquorstore2.DAL;
using Liquorstore2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Liquorstore2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BottleController : Controller
    {
        AppDbContext _db;

        public BottleController(AppDbContext context)
        {
            _db = context;
        }
        public IActionResult Index()
        {
            List<Bottle> bottles = _db.Bottles.Include(b => b.Images).ToList();
            return View(bottles);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Images = await _db.Images.ToListAsync();
            return View();
        }

        //public async Task<IActionResult> Create(CreateBottleVm bottleVM)
        //{
        //    List<Bottle> bottle = 
        //}
    }
}
