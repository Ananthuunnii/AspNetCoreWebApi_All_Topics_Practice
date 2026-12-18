using Microsoft.AspNetCore.Mvc;
using Practice_EMP2.DTOs;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Model;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
//using Practice_EMP2.Services;

namespace Practice_EMP2.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeservice;
        public EmployeeController(IEmployeeService employeeservicee)
        {
            _employeeservice = employeeservicee;
        }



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
            var Data = _employeeservice.CreateEmployee(employee);
            return Ok(Data);
        }

        [HttpPut]
        [Route("UpdateEmployeRecord/{id}")]
        public async Task<IActionResult> UpdateEmployeRecord([FromRoute] int id, [FromBody] EmployeeDto employees)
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



        // API to API communication
        //-------------------------------------------------------------------------------------


        [HttpGet]
        [Route("GetApiToApiConnection")]
        public async Task<IActionResult> GetApiToApiConnection()
        {
            HttpClient client = new HttpClient();
            string url = "https://localhost:7280/api/Employeev2/GetEmployAllRecords";
            HttpResponseMessage response = await client.GetAsync(url);
            HttpContent content = response.Content;

            string result = await content.ReadAsStringAsync();
            return Ok(Content(result, "application/json"));

        }

        [HttpGet]
        [Route("GetEmployeByQueryApiToApi/{id}")]
        public async Task<IActionResult> GetEmployeByQuery_ApiToApi([FromQuery] int id, [FromQuery] string name)
        {
            HttpClient client = new HttpClient();
            string url = $"https://localhost:7280/api/EmployeeV2/GetUsersByQuery?UserId={id}&UserName={name}";
            HttpResponseMessage response = await client.GetAsync(url);
            HttpContent content = response.Content;

            string result = await content.ReadAsStringAsync();
            return Ok(Content(result, "application/json"));
        }

        [HttpPost]
        [Route("CreateUserFromLocalHostApi")]
        public async Task<IActionResult> CreateUserFromLocalHostApi()
        {
            var userDetails = new
            {
                id = 102,
                name = "amar"
            };


            string jsondata = JsonSerializer.Serialize(userDetails);

            StringContent content = new StringContent(jsondata, Encoding.UTF8, "application/json");


            string url = $"https://localhost:7280/api/Employeev2/CreateEmployee";

            HttpClient client = new HttpClient();

            HttpResponseMessage response = await client.PostAsync(url, content);

            string result = await response.Content.ReadAsStringAsync();

            EmployeeDto? nUser = JsonSerializer.Deserialize<EmployeeDto>(result);
            return Content(result, "application/json");
        }

        [HttpPut]
        [Route("UpdateUserFromLocalHostApi")]
        public async Task<IActionResult> UpdateUserFromLocalHostApi(NewUserDto? nUser1)
        {
            var userDetails = new
            {
                id = 5,
                name = "Kasim",
                age = 2
            };

            var UserId = 1;

            string jsondata = JsonSerializer.Serialize(userDetails);

            StringContent content = new StringContent(jsondata, Encoding.UTF8, "application/json");

                string url = $"https://localhost:7280/api/Employeev2/UpdateUserEMP?Uid={UserId}";

            HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.Add("ApiKey", "MISARD@123");

            HttpResponseMessage response = await client.PutAsync(url, content);

            string result = await response.Content.ReadAsStringAsync();

            HttpStatusCode statusCode = response.StatusCode;

            int getcode = (int)response.StatusCode;                 // type converton

            NewUserDto? nUser = JsonSerializer.Deserialize<NewUserDto>(result);
            return Content(result, "application/json");
        }
        [HttpDelete]
        [Route("DeleteEmployeesApiToApi")]
        public async Task<IActionResult> DeleteEmployeesApiToApi([FromQuery] int UserId)
        {

            using HttpClient client = new HttpClient();
            string url = $"https://localhost:7280/api/Employeev2/DeleteOneEmployeeRecord?UserId={UserId}";

            //client.DefaultRequestHeaders.Add("APIKEY","MISARD@123")
            using HttpResponseMessage response = await client.DeleteAsync(url); 

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, result);
            }

            Response.StatusCode = (int)response.StatusCode;
            return Content(result, "application/Json");

        }

        //--------Authentication Test-------------------
        [HttpGet]
        [Route("GetEmployeeTestRecord")]
        public async Task<IActionResult> GetEmployeeTestRecord()
        {
            var isauth = HttpContext.User.Identity.IsAuthenticated;
            if (isauth) 
            {
                var Data = _employeeservice.GetEmployees();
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
                var clames = HttpContext.User.Claims.Select(x =>new 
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
