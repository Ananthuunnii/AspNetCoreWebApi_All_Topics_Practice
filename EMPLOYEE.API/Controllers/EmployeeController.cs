using Microsoft.AspNetCore.Mvc;
using EMPLOYEE.APP;
using Microsoft.AspNetCore.Cors;


namespace EMPLOYEE.API
{
    //[EnableCors("mypolicy")]
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeservice;
        public EmployeeController(IEmployeeService employeeservicee)
        {
            _employeeservice = employeeservicee;
        }


        //[DisableCors]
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
        public async Task<IActionResult> CreateEmployeRecord([FromBody] EmployeeDto employee)
        {            
            var Data = employee;
            return Ok(Data);
        }

        [HttpPut]
        [Route("UpdateEmployeRecord/{id}")]
        public async Task<IActionResult> UpdateEmployeRecord([FromRoute] int id, [FromBody] EmployeeDto employees)
        {
            var Data = employees;
            if (id == null)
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
