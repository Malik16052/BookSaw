using Liquorstore2.Areas.Admin.ViewModels.Review;
using Liquorstore2.DAL;
using Liquorstore2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Liquorstore2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReviewController : Controller
    {
        AppDbContext _db;
        public ReviewController(AppDbContext context)
        {
            _db = context;
        }
        public IActionResult Index()
        {
            var review = _db.Reviews.ToList();
            return View(review);
        }

        public IActionResult Create()
        {
            ViewBag.Bottles = _db.Bottles.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateReviewVm reviewVM)
        {
            Review review = new Review()
            {
                Comment = reviewVM.Comment,
                BottleId = reviewVM.BottleID,
                Name = reviewVM.Name,
                Date = reviewVM.Date
            };

            await _db.Reviews.AddAsync(review);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(p => p.Id == id);
            if(review == null) return NotFound();
            review.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(p => p.Id == id);
            if (review == null) return NotFound();
            review.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Update(int? id)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == id);
            if (review == null) return NotFound();
            ViewBag.Bottles = _db.Bottles.ToList();
            UpdateReviewVm reviewVM = new UpdateReviewVm()
            {
                Id = review.Id,
                Name = review.Name,
                Comment = review.Comment,
                Date = Convert.ToDateTime(review.Date),
                BottleID = review.BottleId
            };
            return View(reviewVM);
        }


        [HttpPost]
        public async Task<IActionResult> Update(UpdateReviewVm reviewVM)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == reviewVM.Id);
            if (review == null) return NotFound();
            review.Comment = reviewVM.Comment;
            review.Name = reviewVM.Name;
            review.BottleId = reviewVM.BottleID;
            reviewVM.Date = Convert.ToDateTime(review.Date);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");

        }

    }
}
