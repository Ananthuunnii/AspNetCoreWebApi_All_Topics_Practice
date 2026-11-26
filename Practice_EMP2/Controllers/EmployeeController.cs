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
        //Start the DI Implemendation - this make loosly coupled  and instanse pass though parapmeter

        private readonly IEmployeeService _employeeservice;
        public EmployeeController(IEmployeeService employeeservicee) // 1. container passes the new instance here
        {
            _employeeservice = employeeservicee; // 2. you save that same instance in the field
        }

        //Stop the DI Implemendation



        [HttpGet]
        [Route("GetEmployeeRecord")]
        public async  Task<IActionResult> GetEmployeeRecord()
        {
            var Data = _employeeservice.GetEmployees();
            return Ok(Data);
        }
        [HttpGet]
        [Route("GetEmployeeById/{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] int id)
        {
            var Data = _employeeservice.GetEmployeeById(id);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }
        [HttpGet]
        [Route("GetEmployeeByName")]
        public async Task<IActionResult> GetEmployeeByName(string name)
        {
            var Data = _employeeservice.GetEmployeeByName(name);
            return Ok();
        }

        [HttpPost]
        [Route("CreateEmployeRecord")]
        public async Task<IActionResult> CreateEmployeRecord([FromBody] Employee employee)
        {            
            var Data = _employeeservice.CreateEmployee(employee);
            return Ok(Data);
        }

        [HttpPut]
        [Route("UpdateEmployeRecord/{id}")]
        public async Task<IActionResult> UpdateEmployeRecord([FromRoute] int id, [FromBody] Employee employees)
        {
            var Data = _employeeservice.UpdateEmployee(id, employees);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }
        [HttpDelete]
        [Route("DeleteEmployeeRecord/{id}")]
        public async Task<IActionResult> DeleteEmployeeRecord(int id)
        {
            var Data = _employeeservice.DeleteEmployee(id);
            if (Data == false)
                return NotFound();
            return Ok(Data);
        }
        [HttpGet]
        [Route("SearchEmployeeRecord/{name}")]
        public async Task<IActionResult> SearchEmployeeRecord(string name)
        {
            var Data = _employeeservice.GetSearchEmployee(name);
            if (Data == null)
                return NotFound();
            return Ok(Data);
        }
    }
}
