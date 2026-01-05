using Liquorstore2.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Liquorstore2.Models
{
    public class Review : BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(10,ErrorMessage = "Name is less than 100 "),MinLength(3,ErrorMessage = "Name is more than 3")]
        public string? Name { get; set; }


        [Required(ErrorMessage = "BattleID is required")]
        [Range(1, 5)]
        public int BottleId { get; set; }


        [Required(ErrorMessage = "Comment is required")]
        [StringLength(100,ErrorMessage = "Comment is less than 100 "),MinLength(3,ErrorMessage = "Comment is more than 3")]
        public string Comment { get; set; }

        public Bottle Bottle { get; set; }


        [Required(ErrorMessage = "Date is required")]
        [StringLength(100,ErrorMessage = "Date is less than 100 "),MinLength(3,ErrorMessage = "Date is more than 3")]
        public string? Date { get; set; }
    }
}
