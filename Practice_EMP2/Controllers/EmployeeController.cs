using Microsoft.AspNetCore.Mvc;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Model;
using Practice_EMP2.Services;

namespace Practice_EMP2.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController : ControllerBase
    {
        IEmployeeService employeeservice;
        public EmployeeController()
        {
            employeeservice = new EmployeeService();
        }
        [HttpGet]
        [Route("GetEmployeeRecord")]
        public async  Task<IActionResult> GetEmployeeRecord()
        {
            //IEmployeeService employeeservice = new EmployeeService();
            var Data = employeeservice.GetEmployees();
            return Ok(Data);
        }
        [HttpGet]
        [Route("GetEmployeeById/{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] int id)
        {
            //IEmployeeService employeeService = new EmployeeService();
            var Data = employeeservice.GetEmployeeById(id);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }
        [HttpGet]
        [Route("GetEmployeeByName")]
        public async Task<IActionResult> GetEmployeeByName(string name)
        {
            //IEmployeeService employeeService = new EmployeeService();
            var Data = employeeservice.GetEmployeeByName(name);
            return Ok();
        }

        [HttpPost]
        [Route("CreateEmployeRecord")]
        public async Task<IActionResult> CreateEmployeRecord([FromBody] Employee employee)
        {
            //IEmployeeService employeeservice = new EmployeeService();
            
            var Data = employeeservice.CreateEmployee(employee);
            return Ok(Data);
        }

        [HttpPut]
        [Route("UpdateEmployeRecord/{id}")]
        public async Task<IActionResult> UpdateEmployeRecord([FromRoute] int id, [FromBody] Employee employees)
        {
            //IEmployeeService employeeService = new EmployeeService();
            var Data = employeeservice.UpdateEmployee(id, employees);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }
        [HttpDelete]
        [Route("DeleteEmployeeRecord/{id}")]
        public async Task<IActionResult> DeleteEmployeeRecord(int id)
        {
            //IEmployeeService employeeService = new EmployeeService();
            var Data = employeeservice.DeleteEmployee(id);
            if (Data == false)
                return NotFound();
            return Ok(Data);
        }
        [HttpGet]
        [Route("SearchEmployeeRecord/{name}")]
        public async Task<IActionResult> SearchEmployeeRecord(string name)
        {
            //IEmployeeService employeeService = new EmployeeService();
            var Data = employeeservice.GetSearchEmployee(name);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }
    }
}
