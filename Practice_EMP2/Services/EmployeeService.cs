
using Microsoft.AspNetCore.Http.HttpResults;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Model;

namespace Practice_EMP2.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> _emplist = new List<Employee>
        {
            new Employee {Id = 1, name = "Antony"},
            new Employee {Id = 2, name = "Shangar"}
        };
        public List<Employee> GetEmployees()
        {
            return _emplist;
        }

        public Employee GetEmployeeById(int id)
        {
            var employee = _emplist.FirstOrDefault(e=> e.Id == id);
            return employee;
        }

        public Employee GetEmployeeByName(string Name)
        {
            var employee = _emplist.FirstOrDefault(e => e.name == Name);
            return employee;
        }

        public Employee CreateEmployee(Employee employee)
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


        public Employee UpdateEmployee(int id,Employee employees)
        {
            var checkid = _emplist.FirstOrDefault(e => e.Id == id);
            if (checkid == null)
                return null;

            checkid.Id = employees.Id;
            checkid.name = employees.name;

            return checkid;
        }

        public bool DeleteEmployee(int id)
        {
            Employee? employees = _emplist.FirstOrDefault(e => e.Id == id);
            if (employees == null)
                return false;
            _emplist.Remove(employees);
            return true;
        }

        public List<Employee> GetSearchEmployee(string name)
        {
            List<Employee> emplist = _emplist.Where(e => e.name.Contains(name)).ToList();
            if (emplist.Count() == null)
                return null;
            return emplist;
        }
    }
}
