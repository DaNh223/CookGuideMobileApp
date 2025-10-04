using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CookGuideAPI.Models
{
    public class DishesModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? IDDishes { get; set; }
        public string? NameDishes { get; set; }

        public string? Steps { get; set; }

        public string? Image { get; set; }

        public string? Materials { get; set; }

      //  public IFormFile? imageFile { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [ForeignKey("User")]
        public int? IDUser { get; set; }
        public virtual UsersModel? User { get; set; }
    }
}
