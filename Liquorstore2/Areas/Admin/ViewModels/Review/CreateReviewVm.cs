using Liquorstore2.Models.Common;

namespace Liquorstore2.Areas.Admin.ViewModels.Review
{
    public class CreateReviewVm : BaseEntity
    {
        public string Comment { get; set; }
        public int BottleID { get; set; }
        public string? Date { get; set; }
        public string? Name { get; set; }
    }
}
