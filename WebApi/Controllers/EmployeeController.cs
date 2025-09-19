using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTO;
using WebApi.Models;
using WebApi.Services.Department;
using WebApi.Services.Employee;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployee _employeeService;

        public EmployeeController(IEmployee employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost(Name = "PostEmployee")]
        public ActionResult PostEmployee([FromForm] Employee body)
        {
            APIresponse response = new APIresponse();

            try
            {
                response.Data = _employeeService.Insert(body);
            }
            catch (Exception ex)
            {
                response.error.code = 1;
                response.error.message = "Error en la ejecución revisar los Logs";
            }

            return Ok(response);
        }

        [HttpGet("{employeeId}", Name = "employeeId")]
        public ActionResult GetEmployeeById(int employeeId)
        {
            APIresponse response = new APIresponse();

            try
            {
                response.Data = _employeeService.GetByID(employeeId);
            }
            catch (Exception ex)
            {
                response.error.code = 1;
                response.error.message = "Error en la ejecución revisar los Logs";
            }

            return Ok(response);
        }



        [HttpPut(Name = "UpdateEmployee")]
        public ActionResult UpdateEmployee([FromForm] UpdateEmployee employeeDto)
        {
            APIresponse response = new APIresponse();

            try
            {
                var updatedEmployee = _employeeService.Update(employeeDto);
                response.Data = updatedEmployee;
            }
            catch (Exception ex)
            {
                response.error.code = 1;
                response.error.message = "Error en la ejecución revisar los Logs";
            }

            return Ok(response);
        }


        [HttpGet(Name = "GetAllEmployees")]
        public ActionResult GetAllEmployees([FromQuery] string? departmentId, string? status, string? startDate, string? endDate)
        {
            APIresponse response = new APIresponse();

            try
            {
                response.Data = _employeeService.GetAll(departmentId, status, startDate, endDate);
            }
            catch (Exception ex)
            {
                response.error.code = 1;
                response.error.message = "Error en la ejecución revisar los Logs";
            }

            return Ok(response);
        }


    }
}
