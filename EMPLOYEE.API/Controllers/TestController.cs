//-----------------------------------------------------Authentication Test-------------------
using EMPLOYEE.APP;
using Microsoft.AspNetCore.Mvc;

namespace EMPLOYEE.API
{           
    [ApiController]
    [Route("api/[Controller]")]
    public class TestController : ControllerBase
    {

        private readonly ITestService _testservice;
        public TestController(ITestService testservice)
        {
            _testservice = testservice;
        }

        /// TestEndpoint
        [HttpGet]
        [Route("GetTestRecord")]
        public async Task<IActionResult> GetEmployeeRecord()
        {
            var Data = _testservice.GetEmployees();
            return Ok(Data);
        }




        [HttpGet]
        [Route("GetEmployeeTestRecord")]
        public async Task<IActionResult> GetEmployeeTestRecord()
        {
            var isauth = HttpContext.User.Identity.IsAuthenticated;
            if (isauth)
            {
                var Data = _testservice.GetEmployees();
                return Ok(Data);
            }
            else
            {
                return Unauthorized("User Not Allowed");
            }
        }
        [HttpGet]
        [Route("GetEmployClames")]
        public IActionResult GetEmployClames()
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var clames = HttpContext.User.Claims.Select(x => new
                {
                    clamexType = x.Type,
                    clamexValue = x.Value
                }).ToList();
                Console.WriteLine(clames);
                return Ok(clames);
            }
            else
            {
                return Unauthorized("you don't have access to this module");
            }
        }
    }
}