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
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartment _departamentService;

        public DepartmentController(IDepartment departamentService)
        {
            _departamentService = departamentService;
        }


        [HttpPost(Name = "PostDepartment")]
        public ActionResult PostDepartment([FromForm] Department body)
        {
            APIresponse response = new APIresponse();

            try
            {
                response.Data = _departamentService.Insert(body.name , body.status);
            }
            catch (Exception ex)
            {
                // ex.Message se envia al log
                response.error.code = 1;
                response.error.message = "Error en la ejecución revisar los Logs";
            }

            return Ok(response);
        }


        [HttpGet("{departmentId}", Name = "departmentId")]
        public ActionResult GetDepartmentById(int departmentId)
        {
            APIresponse response = new APIresponse();

            try
            {
                response.Data = _departamentService.GetByID(departmentId);
            }
            catch (Exception ex)
            {
                response.error.code = 1;
                response.error.message = "Error en la ejecución revisar los Logs";
            }

            return Ok(response);
        }


        [HttpPut(Name = "UpdateDepartament")]
        public ActionResult UpdateDepartament([FromForm] UpdateDepartment departamentDto)
        {
            APIresponse response = new APIresponse();

            try
            {
                var rowsAffected = 1;
                var updatedEmployee = _departamentService.Update(departamentDto);
                
                if (departamentDto.Status == "Inactive")
                {
                    rowsAffected = _departamentService.DisableEmployeesByDepartment(departamentDto.DepartmentId);
                }

                var obj = new { Departament = updatedEmployee, RowsAffected = rowsAffected };

                response.Data = obj;
            }
            catch (Exception ex)
            {
                response.error.code = 1;
                response.error.message = @$"Error en la ejecución revisar los Logs --> {ex.Message}";
            }

            return Ok(response);
        }


        [HttpGet(Name = "GetAllDepartments")]
        public ActionResult GetAllDepartments([FromQuery] string? status)
        {
            APIresponse response = new APIresponse();

            try
            {
                response.Data = _departamentService.GetAll(status);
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
