using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }

        //api/users/{userID}
        [HttpGet("{userID:guid}")]
        public async Task<IActionResult> GetUserByUserID([FromRoute] Guid? userID)
        {

            //await Task.Delay(10000);
            //throw new Exception("This is a test exception");
            //throw new NotImplementedException("This is a test argument null exception");

            if (userID == null || userID == Guid.Empty)
            {
                return BadRequest("Invalid UserID");
            }
            UserDTO? user = await _usersService.GetUserByUserID(userID);
            if (user == null)
            {
                return NotFound(user);
            }
            return Ok(user);
        }
    }
}
