using Liquorstore2.Models.Common;

namespace Liquorstore2.Models
{
    public class Bottle : BaseEntity
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public List<Image> Images { get; set; }
        public List<Review> Reviews { get; set; }
    }
}
