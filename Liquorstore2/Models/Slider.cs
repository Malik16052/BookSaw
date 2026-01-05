using Liquorstore2.Models.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Liquorstore2.Models
{
    public class Slider : BaseEntity
    {

        [Required(ErrorMessage = "Name is required")]
        [
            StringLength(20,ErrorMessage = "Name length must be less than 20 characters"), 
            MinLength(3,ErrorMessage = "Name length must be more than 3 characters")
        ]
        public string Name { get; set; }


        public string? Image { get; set; }

        [NotMapped]
        public IFormFile ImageFile { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(20,ErrorMessage = "Description length must be less than 20 characters"), 
            MinLength(5,ErrorMessage = "Description length must be more than 5 characters")
        ]
        public string Description { get; set; }

    }
}
