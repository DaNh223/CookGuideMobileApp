using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CookGuideAPI.Models
{
    public class WishlistModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? IDWishlist { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [ForeignKey("User")]
        public int? IDUser { get; set; }
        public virtual UsersModel? User { get; set; }


        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [ForeignKey("Dishes")]
        public int? IDDishes { get; set; }
        public virtual DishesModel? Dishes { get; set; }
    }
}
