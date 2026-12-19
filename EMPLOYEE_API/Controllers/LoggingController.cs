using Microsoft.AspNetCore.Mvc;

namespace EMPLOYEE_API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class LoggingController:ControllerBase
    {
        [HttpPost]
        [Route("SignIn")]
        public IActionResult SignIn([FromHeader] string Username, [FromHeader]string password)
        {
            if (Username == "Loky" && password == "Loky")
            {
                Console.WriteLine($"I am inside loggin middleware");
                Console.WriteLine($"UserName of logged in Person : {Username}");
                HttpContext.Request.Headers["Username"] = Username;
                return Ok("SignIn Sucessfull");
            }
            return Unauthorized("Unautherised User");
        }
    }
}
