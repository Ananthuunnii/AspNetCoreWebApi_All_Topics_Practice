using Practice_EMP2.DTOs;
using Practice_EMP2.Model;


namespace Practice_EMP2.Interfaces
{
    public interface IEmployeeService
    {
        List<EmployeeDto> GetEmployees();
        EmployeeDto? GetEmployeeById(int id);
        List<EmployeeDto> GetSearchEmployee(string name);
        EmployeeDto? GetEmployeeByName(string Name);
        EmployeeDto CreateEmployee(EmployeeDto employee);
        EmployeeDto? UpdateEmployee(int id, EmployeeDto employees);
        bool DeleteEmployee(int id);
    }
}
