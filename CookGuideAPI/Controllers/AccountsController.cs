using CookGuideAPI.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CookGuideAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        public DataContext dataContext { get; set; }

        public AccountsController(DataContext _dataContext)
        {
            this.dataContext = _dataContext;
        }

        [HttpGet]
        public IEnumerable<AccountsModel> Get()
        {
            return this.dataContext.Accounts.ToList();
        }

        [HttpPost]
        public async Task<ActionResult> UpdateAccount([FromBody] AccountsModel _account)
        {
            var searchAccount = await dataContext.Accounts.FindAsync(_account.IDAccount);
            if (searchAccount == null)
            {
                return NotFound("Tài khoản không tồn tại");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            searchAccount.Password = _account.Password;
            dataContext.Accounts.Update(searchAccount);
            await dataContext.SaveChangesAsync();
            return Ok();
        }

    }
}
