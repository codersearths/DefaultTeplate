using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Controllers.Account
{
    [Authorize]
    [SessionCheck]
    [Route("Account/api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IOrgRegistration _iorgregistration;
        private readonly IUtility _utilityServices;
        private readonly IWebHostEnvironment _env;
        public AccountController(IOrgRegistration iorgregistrationservices, IUtility _utility, IWebHostEnvironment env)
        {
            _iorgregistration = iorgregistrationservices;
            _utilityServices = _utility;
            _env = env;
        }
        [AuthorizeFormAccess("Account", "View")]
        [HttpPost("GetDeviceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDeviceDetails([FromBody] Cls_GetDeviceDetailsInAccount cls_GetLogAndDevice)
        {
            try
            {
                cls_GetLogAndDevice.Type = Convert.ToInt32(HttpContext.Session.GetInt32("UserType"));
                cls_GetLogAndDevice.Org_id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
                cls_GetLogAndDevice.Empid = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));
                DataSet result = await _iorgregistration.GetDeviceDetailsAccount(cls_GetLogAndDevice);
                return Ok(JsonConvert.SerializeObject(result));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error");
            }
        }
        [AuthorizeFormAccess("Account", "View")]
        [HttpPost("GetDeviceThroughScreen")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDeviceThroughScreen([FromBody] Cls_GetDeviceDetailsInAccount cls_GetLogAndDevice)
        {
            try
            {
                cls_GetLogAndDevice.Type = Convert.ToInt32(HttpContext.Session.GetInt32("UserType"));
                cls_GetLogAndDevice.Org_id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
                cls_GetLogAndDevice.Empid = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));
                DataSet result = await _iorgregistration.GetDeviceDetailsAccount(cls_GetLogAndDevice);
                return Ok(JsonConvert.SerializeObject(result));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error");
            }
        }
        [AuthorizeFormAccess("Account", "View")]
        [HttpPost("GetLogsDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetLogsDetails([FromBody] Cls_GetLogAndDevice cls_GetLogAndDevice)
        {
            try
            {
                cls_GetLogAndDevice.Type = Convert.ToInt32(HttpContext.Session.GetInt32("UserType"));
                cls_GetLogAndDevice.Org_id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
                cls_GetLogAndDevice.Empid = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));
                string searchValue = cls_GetLogAndDevice.search?.value?.Trim() ?? "";
                DataSet result = await _iorgregistration.GetDeviceDetailsAndLogs(cls_GetLogAndDevice);
                if (result == null || result.Tables.Count == 0 || result.Tables[0].Rows.Count == 0)
                {
                    return Ok(new
                    {
                        draw = cls_GetLogAndDevice.draw,
                        recordsTotal = 0,
                        recordsFiltered = 0,
                        data = new List<object>() // empty list
                    });
                }
                var data = result.Tables[0];
                var totalCount = Convert.ToInt32(result.Tables[1].Rows[0]["TotalCount"]);
                if (!string.IsNullOrEmpty(searchValue))
                {
                    var filtered = data.AsEnumerable().Where(row =>
                        row.ItemArray.Any(col => col.ToString().Contains(searchValue, StringComparison.OrdinalIgnoreCase))
                    );
                    data = filtered.Any() ? filtered.CopyToDataTable() : data.Clone();
                }
                var list = data.AsEnumerable().Select(row => data.Columns.Cast<DataColumn>()
            .ToDictionary(col => col.ColumnName, col => row[col])).ToList();

                return Ok(new
                {
                    draw = cls_GetLogAndDevice.draw,
                    recordsTotal = totalCount,
                    recordsFiltered = totalCount,
                    data = list
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error");
            }
        }

        [AuthorizeFormAccess("Account", "View")]
        [HttpPost("GetAccountDropdownDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAccountDropdownDetails([FromBody] Cls_GetDeviceDetailsInAccount cls_GetLogAndDevice)
        {
            try
            {
                cls_GetLogAndDevice.Org_id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
                cls_GetLogAndDevice.Empid = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));
                cls_GetLogAndDevice.Type = Convert.ToInt32(HttpContext.Session.GetInt32("UserType"));
                DataSet result = await _iorgregistration.GetDeviceDetailsAccount(cls_GetLogAndDevice);
                return Ok(JsonConvert.SerializeObject(result));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error");
            }
        }

        [AuthorizeFormAccess("Account", "View")]
        [HttpPost("ExcelExport")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ExcelExport([FromBody] Cls_GetDeviceDetailsInAccount cls_GetLogAndDevice)
        {
            try
            {
                cls_GetLogAndDevice.Org_id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
                cls_GetLogAndDevice.Empid = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));
                cls_GetLogAndDevice.Type = Convert.ToInt32(HttpContext.Session.GetInt32("UserType"));
                DataSet result = await _iorgregistration.GetDeviceDetailsAccount(cls_GetLogAndDevice);
                if (result == null || result.Tables.Count == 0)
                    return StatusCode(404, $"No found data!...");

                DataTable dt = result.Tables[0];
                byte[] fileBytes = ExcelExportHelper.ExportToExcel(dt, "LogsReport");

                return File(fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "LogsReport.xlsx");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error");
            }
        }

    }
}
