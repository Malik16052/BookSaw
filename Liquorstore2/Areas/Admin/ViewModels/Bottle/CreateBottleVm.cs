using Liquorstore2.Models;

namespace Liquorstore2.Areas.Admin.ViewModels.Bottle
{
    public class CreateBottleVm
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public List<Image> Images { get; set; }
    }
}
