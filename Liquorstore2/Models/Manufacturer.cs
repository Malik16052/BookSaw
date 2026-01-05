using Liquorstore2.Models.Common;

namespace Liquorstore2.Models
{
    public class Manufacturer : BaseEntity
    {
        public string Content { get; set; }
        public int BottleId { get; set; }
        public Bottle Bottle { get; set; }
    }
}
