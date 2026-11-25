
using Practice_EMP2.Interfaces;
using Practice_EMP2.Model;

namespace Practice_EMP2.Services
{
    public class EmployeeService : IEmployeeService
    {
        public List<Employee> GetEmployees()
        {
            return new List<Employee>
            {
                new Employee {Id = 1, name = "Antony"},
                new Employee {Id = 2, name = "Shangar"}
            };
        }
    }
}
