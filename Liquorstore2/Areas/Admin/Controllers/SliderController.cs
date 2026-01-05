using Liquorstore2.DAL;
using Liquorstore2.Helpers.ImageUpload;
using Liquorstore2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Liquorstore2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        AppDbContext _db;
        IWebHostEnvironment _env;
        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _db = context;
            _env = env;
        }
        public IActionResult Index()
        {
            var sliders = _db.Sliders.ToList();
            return View(sliders);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Slider slider)
        {
            #region File Upload
            if (!slider.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File type must be image");
                return View();
            }

            if(slider.ImageFile.Length > 2* 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image size must be less than 2MB");
                return View();
            }


            var fileName = slider.ImageFile.SaveImage(_env, "Uploads/Slider");
            slider.Image = fileName;

            // wwwwroot hissesine Uploads/Slider folderi yaradiriq
            // sonra Slider-in Image property-sine faylin adini set edirik(IFormFile-dan gelen ImageFile).
            // form hissesinde enctype="multipart/form-data" olmalidir ki, fayl yuklenmesi mumkun olsun ve type="file" input elemani olmalidir. ve name-i ImageFile olmalidir ki, modeldeki property-ile eynilesin.
            // index icinde sekil gosterilmesi ucun src="~/Uploads/Slider/@ite,.Images" yaziriq.
            // seklin olcusunu yoxlamaq ucun if(slider.ImageFile.Length > 2 * 1024 * 1024) kimi yoxlama edirik.
            // yazdigimiz actionlari qisaltmag ucun Helpers icinde ImageUpload ve DeleteImage yaradib qisa Extension metodunun yaziriq.
            // SaveImage ve DeleteImage metodlari ImageExtension class-inda yazilib.
            //yazdigimiz metodlari gelib actionlarda cagiririq.

            #endregion

            if (!ModelState.IsValid)
                {
                    return View();
                }
            if (slider == null) return NotFound();
            _db.Add(slider);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if(id == null) return NotFound();
            Slider slider = _db.Sliders.FirstOrDefault(p => p.Id == id);
            if (slider == null) return NotFound();
            slider.Image.DeleteImage(_env, "Uploads/Slider");
            _db.Sliders.Remove(slider);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }

        public IActionResult Update(int? id)
        {
            if(id == null) return NotFound();
            var slider = _db.Sliders.FirstOrDefault(p => p.Id == id);
            if(slider == null) return NotFound();
            return View(slider);
        }


        [HttpPost]
        public IActionResult Update(Slider newslider)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }
            if (newslider == null) return NotFound();
            var oldslider = _db.Sliders.FirstOrDefault(p => p.Id == newslider.Id);
            if (oldslider == null) return NotFound();
            oldslider.Name = newslider.Name;
            oldslider.Image = newslider.Image;
            oldslider.Description = newslider.Description;
            _db.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}
