using Microsoft.AspNetCore.Http;

namespace CookGuideUI.Model
{
    public partial class DishesModel
    {
        public int? IDDishes { get; set; }

        public string? NameDishes { get; set; }

        public string? Steps { get; set; }

        public string? Image { get; set; }

        public string? Materials { get; set; }

        public int? IDUser { get; set; }

     //   public IFormFile? imageFile { get; set; }
    }
}
