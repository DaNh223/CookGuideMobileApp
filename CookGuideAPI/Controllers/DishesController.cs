using CookGuideAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CookGuideAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DishesController : ControllerBase
    {
        public DataContext dataContext { get; set; }

        public DishesController(DataContext _dataContext)
        {
            dataContext = _dataContext;
        }


        [HttpGet]
        public ActionResult<IEnumerable<DishesModel>> GetAll()
        {
            var dishes = dataContext.Dishes.ToList();
            return dishes;
        }


        //[HttpGet("{idDishes}")]
        //public async Task<ActionResult<DishesModel?>> GetByIdDishes(int idDishes)
        //{
        //    var dish = await dataContext.Dishes.FindAsync(idDishes);
        //    return dish;
        //}

        [HttpGet("{idUser}")]
        public ActionResult<IEnumerable<DishesModel>> GetByIdUser(int idUser)
        {
            var dish = dataContext.Dishes.Where(x => x.IDUser == idUser).ToList();
            return dish;
        }

        [HttpGet("{name}")]
        public ActionResult<IEnumerable<DishesModel>> GetByNameDishes(string name)
        {
            var dishesSearch = dataContext.Dishes.Where(dish => dish.NameDishes.Contains(name)).ToList();
            return dishesSearch;
        }

        [HttpGet("{material}")]
        public ActionResult<IEnumerable<DishesModel>> GetByMaterialDishes(string material)
        {
            var dishesSearch = dataContext.Dishes.Where(dish => dish.Materials.Contains(material)).ToList();
            return dishesSearch;
        }

        [HttpPost]
        public async Task<ActionResult> AddDishes([FromBody] DishesModel _dishesModel)
        {
            var user = await dataContext.Users.FindAsync(_dishesModel.IDUser);
            if (user == null)
            {
                return NotFound("Không tồn tại người dùng này");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var disheOBJ = new DishesModel
            {
                NameDishes = _dishesModel.NameDishes,
                Steps = _dishesModel.Steps,
                Image = _dishesModel.Image,
                Materials = _dishesModel.Materials,
                IDUser = _dishesModel.IDUser
            };

            await dataContext.Dishes.AddAsync(disheOBJ);
            await dataContext.SaveChangesAsync();
            //return CreatedAtAction(nameof(GetById), new { id = disheOBJ.IDDishes }, disheOBJ);
            return Ok();
        }


        [HttpPost]
        public async Task<ActionResult> UpdateDishe(DishesModel _dishesModel)
        {
            var existingDish = await dataContext.Dishes.FindAsync(_dishesModel.IDDishes);
            if (existingDish == null)
            {
                return NotFound("Món ăn không tồn tại");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            existingDish.NameDishes = _dishesModel.NameDishes;
            existingDish.Steps = _dishesModel.Steps;
            existingDish.Image = _dishesModel.Image;
            existingDish.Materials = _dishesModel.Materials;

            dataContext.Dishes.Update(existingDish);
            await dataContext.SaveChangesAsync();

            return Ok();
        }


        [HttpPost]
        public async Task<ActionResult> UploadImage(IFormFile imageFile)
        {
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }
            var imageName = imageFile.FileName.Replace(" ", "");
            var imageAPI = @"http://10.0.2.2:5070/images/" + imageName;
            var path = Path.Combine(uploadFolder, imageName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return Ok($"{imageAPI}");
        }


        [HttpGet("{id}")]
        public async Task<ActionResult> DeleteDishes(int id)
        {
            var existingDish = await dataContext.Dishes.FindAsync(id);
            if (existingDish == null)
            {
                return NotFound("Món ăn không tồn tại");
            }

            dataContext.Dishes.Remove(existingDish);
            await dataContext.SaveChangesAsync();

            return Ok();
        }
   
    }
}
