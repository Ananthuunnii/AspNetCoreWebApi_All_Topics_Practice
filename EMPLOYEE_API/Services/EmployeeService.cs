
using Microsoft.AspNetCore.Http.HttpResults;
using Practice_EMP2.DTOs;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Model;

namespace Practice_EMP2.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly List<EmployeeDto> _emplist = new List<EmployeeDto>
        {
            new EmployeeDto {Id = 1, Name = "Antony"},
            new EmployeeDto {Id = 2, Name = "Shangar"},
            new EmployeeDto {Id = 3, Name = "Das"},
            new EmployeeDto {Id = 4, Name = "JackyChan"}
        };
        private readonly List<Employee> _emplist2 = new List<Employee>
        {
            new Employee {Id = 1, Name = "Antony", Designation = "Software Engineer",Salary = 200000, Age = 35},
            new Employee {Id = 2, Name = "Shangar",Designation = "FullStack Enginer",Salary = 130000, Age = 28}
        };
        public List<EmployeeDto> GetEmployees()
        {
            return _emplist;
        }

        public EmployeeDto? GetEmployeeById(int id)
        {
            var employee = _emplist.FirstOrDefault(e=> e.Id == id);
            return employee;
        }

        public EmployeeDto? GetEmployeeByName(string Name)
        {
            var employee = _emplist.FirstOrDefault(e => e.Name == Name);
            return employee;
        }

        public EmployeeDto CreateEmployee(EmployeeDto employee)
        {
            if (_emplist.Count() <= 0)
            {
                employee.Id = 1;
            }
            else
            {
                var empmax = _emplist.Max(e=> e.Id)+1;
                employee.Id = empmax;
            }
            _emplist.Add(employee);
            return employee;
        }


        public EmployeeDto UpdateEmployee(int id, EmployeeDto employees)
        {
            var checkid = _emplist.FirstOrDefault(e => e.Id == id);
            if (checkid == null)
                return null;

            checkid.Id = employees.Id;
            checkid.Name = employees.Name;

            return checkid;
        }

        public bool DeleteEmployee(int id)
        {
            EmployeeDto? employees = _emplist.FirstOrDefault(e => e.Id == id);
            if (employees == null)
                return false;
            _emplist.Remove(employees);
            return true;
        }

        public List<EmployeeDto> GetSearchEmployee(string name)
        {
            List<EmployeeDto> emplist = _emplist.Where(e => e.Name.Contains(name)).ToList();
            if (emplist.Count() == null)
                return null;
            return emplist;
        }
    }
}
