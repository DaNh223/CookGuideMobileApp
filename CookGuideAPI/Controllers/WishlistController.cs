using CookGuideAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CookGuideAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        public DataContext dataContext { get; set; }

        public WishlistController(DataContext _dataContext)
        {
            this.dataContext = _dataContext;
        }

        [HttpGet("{idUser}/{idDishes}")]
        public ActionResult<int> GetDishesWishlist(int idUser, int idDishes)
        {
            var wishlists = dataContext.Wishlists
                              .Include(wish => wish.Dishes)
                              .Where(wish =>wish.IDUser == idUser && wish.IDDishes == idDishes)                              
                              .ToList();
            
            return wishlists.Count;
        }

        [HttpGet("{idUser}")]
        public ActionResult<IEnumerable<DishesModel>> GetByIdUser(int idUser)
        {
            var wishlists = dataContext.Wishlists
                              .Include(wish => wish.Dishes)
                              .Where(wish => wish.IDUser == idUser)
                              .Select(wish => wish.IDDishes)
                              .ToList();
            var dishes = dataContext.Dishes
                              .Where(wish => wishlists.Contains(wish.IDDishes))
                              .ToList();
            return dishes;
        }

        [HttpPost]
        public async Task<ActionResult> AddToWishlist([FromBody] WishlistModel _wishlistModel)
        {
            var user = dataContext.Wishlists.FirstOrDefault(x => x.IDUser == _wishlistModel.IDUser && x.IDDishes == _wishlistModel.IDDishes);
            if (user != null)
            {
                return NotFound("Món ăn đã tồn tại");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var wishlistOBJ = new WishlistModel
            {
                IDUser = _wishlistModel.IDUser,
                IDDishes = _wishlistModel.IDDishes
            };

            await dataContext.Wishlists.AddAsync(wishlistOBJ);
            await dataContext.SaveChangesAsync();

            return Ok();
        }

        [HttpPost]
        public async Task<ActionResult> RemoveToWishlist([FromBody] WishlistModel _wishlistModel)
        {
            var wishlistToRemove =  dataContext.Wishlists.FirstOrDefault(x => x.IDUser == _wishlistModel.IDUser && x.IDDishes == _wishlistModel.IDDishes); // Giả sử ID là khóa chính
            if (wishlistToRemove == null)
            {
                return NotFound(); 
            }

            dataContext.Wishlists.Remove(wishlistToRemove); 
            await dataContext.SaveChangesAsync(); 

            return Ok(); 

        }
    }
}
