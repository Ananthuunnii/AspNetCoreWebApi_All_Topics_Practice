using EMPLOYEE.DOM;
using System;
using System.Collections.Generic;
namespace EMPLOYEE.INFRA
{
    public class EmployeeRepo : IEmployeeRepo
    {
        public List<EmployeeDto> GetUsers()
        {
             return new List<EmployeeDto>()
            {
                new EmployeeDto {Id = 1, Name = "Antony"},
                new EmployeeDto {Id = 2, Name = "Shangar"},
                new EmployeeDto {Id = 3, Name = "Das"},
                new EmployeeDto {Id = 4, Name = "JackyChan"}
            };
        }
    }
}
