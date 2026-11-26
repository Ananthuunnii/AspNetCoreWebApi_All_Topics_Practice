using Practice_EMP2.Model;

namespace Practice_EMP2.Interfaces
{
    public interface IEmployeeService
    {
        List<Employee> GetEmployees();
        Employee GetEmployeeById(int id);
        List<Employee> GetSearchEmployee(string name);
        Employee GetEmployeeByName(string Name);
        Employee CreateEmployee(Employee employee);
        Employee UpdateEmployee(int id,Employee employees);
        bool DeleteEmployee(int id);
    }
}
