using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers.Dashboard
{
    [Authorize]
    [SessionCheck]
    [Route("Dashboard/api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboard _dashboard;
        private readonly IUtility _utilityServices;
        private readonly IWebHostEnvironment _env;
        public DashboardController(IDashboard _dashboards, IUtility _utility, IWebHostEnvironment env)
        {
            _dashboard = _dashboards;
            _utilityServices = _utility;
            _env = env;
        }

        [AuthorizeFormAccess("Dashboard","View")]
        [HttpPost("DashboardSearch")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DashboardSearch([FromBody] Cls_Dashboard cls_Dashboard)
        {
            try
            {
                cls_Dashboard.org_id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
                cls_Dashboard.emp_id = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));
                DataSet result = await _dashboard.DashboardSearch(cls_Dashboard);
                return Ok(JsonConvert.SerializeObject(result));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error");
            }
        }
    }
}
