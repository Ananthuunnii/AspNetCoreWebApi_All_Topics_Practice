using EMPLOYEE.DOM;
using EMPLOYEE.INFRA;



namespace EMPLOYEE.APP
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeerepo;

        public EmployeeService(IEmployeeRepo employeerepo)
        {
            _employeerepo = employeerepo;
        }


        public List<EmployeeDto> GetEmployees()
        {
            var data = _employeerepo.GetUsers();
            return data;
        }

        public EmployeeDto? GetEmployeeById(int id)
        {
            var data = _employeerepo.GetUsers();
            var employee = data.FirstOrDefault(e=> e.Id == id);
            return employee;
        }

        public EmployeeDto? GetEmployeeByName(string Name)
        {
            var data = _employeerepo.GetUsers();
            var employee = data.FirstOrDefault(e => e.Name == Name);
            return employee;
        }

        public EmployeeDto CreateEmployee(EmployeeDto employee)
        {
            var data = _employeerepo.GetUsers();
            if (data.Count() <= 0)
            {
                employee.Id = 1;
            }
            else
            {
                var empmax = data.Max(e=> e.Id)+1;
                employee.Id = empmax;
            }
            data.Add(employee);
            return employee;
        }


        public EmployeeDto UpdateEmployee(int id, EmployeeDto employees)
        {
            var data = _employeerepo.GetUsers();
            var checkid = data.FirstOrDefault(e => e.Id == id);
            if (checkid == null)
                return null;

            checkid.Id = employees.Id;
            checkid.Name = employees.Name;

            return checkid;
        }

        public bool DeleteEmployee(int id)
        {
            var data = _employeerepo.GetUsers();
            EmployeeDto? employees = data.FirstOrDefault(e => e.Id == id);
            if (employees == null)
                return false;
            data.Remove(employees);
            return true;
        }

        public List<EmployeeDto> GetSearchEmployee(string name)
        {
            var data = _employeerepo.GetUsers();
            List<EmployeeDto> emplist = data.Where(e => e.Name.Contains(name)).ToList();
            if (emplist.Count() == null)
                return null;
            return emplist;
        }
    }
}
