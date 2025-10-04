using CookGuideAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CookGuideAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        public DataContext dataContext { get; set; }

        public UsersController(DataContext _dataContext)
        {
            this.dataContext = _dataContext;
        }

        [HttpGet("{email}/{password}")]
        public ActionResult<UsersModel> GetUserAccount(string email, string password)
        {
            var userAccount = dataContext.Users.Include(userAccount => userAccount.Account).FirstOrDefault(user => user.Account.Email == email && user.Account.Password == password);
            if (userAccount == null)
            {
                return NotFound();
            }
            return userAccount;
        }


        [HttpPost]
        public IActionResult Register([FromBody] UsersModel infoObj)
        {
            var userAccount = dataContext.Users.Include(userAccount => userAccount.Account).FirstOrDefault(user => user.Account.Email == infoObj.Account.Email);

            if (userAccount != null)
            {
                return Conflict("Email is exist");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var accountObj = new AccountsModel
            {
                Email = infoObj.Account.Email,
                Password = infoObj.Account.Password
            };

            dataContext.Accounts.Add(accountObj);
            dataContext.SaveChanges();

            int newAccountId = (int)accountObj.IDAccount;

            infoObj.IDAccount = newAccountId;

            dataContext.Users.Add(infoObj);
            dataContext.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateUsers([FromBody] UsersModel infoObj)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingAccount = dataContext.Accounts.FirstOrDefault(account => account.IDAccount == infoObj.IDAccount);

            if (existingAccount == null)
            {
                return NotFound("Không tìm thấy tài khoản.");
            }

            existingAccount.Email = infoObj.Account.Email;


            var existingUser = dataContext.Users.FirstOrDefault(user => user.IDUser == infoObj.IDUser);
            if (existingUser == null)
            {
                return NotFound("Không tìm thấy người dùng.");
            }
            existingUser.Name = infoObj.Name;

            dataContext.Accounts.Update(existingAccount);
            dataContext.SaveChanges();

            dataContext.Users.Update(existingUser);
            dataContext.SaveChanges();


            return Ok();

        }

		[HttpPost]
		public IActionResult ChangePass([FromBody] Dictionary<string, string> requestData)
		{
			string email = requestData["email"];
			string password = requestData["password"];

			if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
			{
				return BadRequest("Email và mật khẩu không được để trống.");
			}

			var existingUser = dataContext.Users.Include(userAccount => userAccount.Account).FirstOrDefault(user => user.Account.Email == email);

			if (existingUser == null)
			{
				return NotFound("Không tìm thấy tài khoản.");
			}
			else
			{
				existingUser.Account.Password = password;
				dataContext.SaveChanges();
				return Ok();
			}
		}

        [HttpPost]
        public IActionResult IsAccountExist([FromBody] string email)
        {
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			var existingUser = dataContext.Users.Include(userAccount => userAccount.Account).FirstOrDefault(user => user.Account.Email == email);

            if (existingUser == null)
            {
                return Conflict("Không tìm thấy tài khoản.");
            }
            return Ok();
        }


    }
}
