using EMPLOYEE.DOM;

namespace EMPLOYEE.INFRA
{
    public interface IEmployeeRepo
    {
        public List<EmployeeDto> GetUsers();
    }
}
