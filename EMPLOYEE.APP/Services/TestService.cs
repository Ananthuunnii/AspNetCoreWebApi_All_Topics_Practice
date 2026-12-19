using EMPLOYEE.DOM;
using EMPLOYEE.INFRA;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMPLOYEE.APP
{
    public class TestService : ITestService
    {
        private readonly IEmployeeRepo _employeerepo;

        public TestService(IEmployeeRepo employeerepo)
        {
            _employeerepo = employeerepo;
        }


        public List<EmployeeDto> GetEmployees()
        {
            var data = _employeerepo.GetUsers();
            return data;
        }
    }
}
