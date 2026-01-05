namespace Liquorstore2.Areas.Admin.ViewModels.Review
{
    public class UpdateReviewVm
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Comment { get; set; }
        public DateTime Date { get; set; }
        public int BottleID { get; set; }
    }
}
