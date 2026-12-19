using EMPLOYEE.APP;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text;
using System.Text.Json;

namespace EMPLOYEE.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployRecordFethingController :ControllerBase
    {
        private readonly IEmployRecordFethingService _emprecordfetch;
        public EmployRecordFethingController(IEmployRecordFethingService emprecordfetch)
        {
            _emprecordfetch = emprecordfetch;
        }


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






    }

}
