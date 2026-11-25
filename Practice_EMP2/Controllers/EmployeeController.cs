using Microsoft.AspNetCore.Mvc;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Services;

namespace Practice_EMP2.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        [Route("GetEmployeeRecord")]
        public async  Task<IActionResult> GetEmployeeRecord()
        {
            IEmployeeService employeeservice = new EmployeeService();
            var Data = employeeservice.GetEmployees();
            return Ok(Data);
        }
    }
}
