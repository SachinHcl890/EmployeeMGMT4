using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EmployeeAPI.Models;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees=new ()
        {
            new Employee
            {
                Id=1,
                Name="Rishabh",
                Department="It",
                Designation="Student",
                Salary=100
            },
             new Employee
            {
                Id=2,
                Name="Sachin",
                Department="CS",
                Designation="Student",
                Salary=200
            }
        };
        [HttpGet]
        public ActionResult<List<Employee>> getEmployees()
        {
            return Ok(employees);
        }
         [HttpGet("id")]
        public ActionResult<List<Employee>> getEmployeeById(int id)
        {
            var employee=employees.FirstOrDefault(t=>t.Id==id);
            if(employee==null) return NotFound("Employee not found");
            return Ok(employee);
        }


    }
}