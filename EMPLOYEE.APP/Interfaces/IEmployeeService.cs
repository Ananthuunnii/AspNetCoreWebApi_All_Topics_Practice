using EMPLOYEE.DOM;
namespace EMPLOYEE.APP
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
