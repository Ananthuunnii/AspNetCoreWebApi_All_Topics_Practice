using EMPLOYEE.DOM;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMPLOYEE.APP
{
    public interface ITestService
    {
        List<EmployeeDto> GetEmployees();
    }
}
