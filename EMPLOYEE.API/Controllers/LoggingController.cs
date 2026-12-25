using Microsoft.AspNetCore.Mvc;

namespace EMPLOYEE.API
{
    [ApiController]
    [Route("api/[Controller]")]
    public class LoggingController:ControllerBase
    {
        [HttpPost("SignIn")]
        //[Route("SignIn")]
        public IActionResult SignIn([FromHeader] string Username, [FromHeader]string password)
        {
            if (Username != "Lokey" && password != "Lokey")
            {
                return Unauthorized("Unautherised User");
            }
            Console.WriteLine($"UserName of logged in Person : {Username}");
            string cookie = HttpContext.Request.Cookies[".AspNetCore.Cookies"];
            return Ok(cookie);
            
        }
    }
}
