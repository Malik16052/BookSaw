using Liquorstore2.Models.Common;

namespace Liquorstore2.Models
{
    public class Image : BaseEntity
    {
        public string ImgUrl { get; set; }
        public Bottle bottle { get; set; }
        public int BottleId { get; set; }
        public bool IsPrimary { get; set; } = false;
    }
}
