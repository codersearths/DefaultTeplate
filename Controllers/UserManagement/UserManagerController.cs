using WebApplication1.API_Request_Model;
using WebApplication1.Interfacess;
using WebApplication1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;

namespace WebApplication1.Controllers
{
    [Authorize]
    [SessionCheck]
    [Route("UserManagement/api/[controller]")]
    [ApiController]
    public class UserManagerController : ControllerBase
    {
        private readonly IUserManagement _userManagementService;
        private readonly IWebHostEnvironment _env;
        public UserManagerController(IUserManagement userManagementService, IWebHostEnvironment env)
        {
            _userManagementService = userManagementService;
            _env = env;
        }

        #region Menu Master
        [HttpPost("SaveMenu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SaveMenu(MenuRequestModel menuRequest)
        {
            menuRequest.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));

            if (menuRequest == null)
            {
                return BadRequest("Invalid menu request.");
            }
            DataTable result = await _userManagementService.AddMenu(
                menuRequest.MId,
                menuRequest.MenuName,
                menuRequest.ParentId,
                menuRequest.Priority,
                menuRequest.Status,
                menuRequest.CreatedBy,
                menuRequest.Spmode
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("BindMenu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BindMenu(MenuRequestModel menuRequest)
        {
            menuRequest.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));

            if (menuRequest == null)
            {
                return BadRequest("Invalid menu request.");
            }
            DataTable result = await _userManagementService.AddMenu(
                menuRequest.MId,
                menuRequest.MenuName,
                menuRequest.ParentId,
                menuRequest.Priority,
                menuRequest.Status,
                menuRequest.CreatedBy,
                menuRequest.Spmode
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [HttpPost("SearchMenu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchMenu(SearchMenuRequestModel obj)
        {

            DataSet result = await _userManagementService.SearchMenu(
                obj.MId,
                obj.MenuName,
                obj.PageNo,
                obj.PageSize,
                obj.Status,
                obj.Spmode
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        #endregion

        #region Role Master
        [HttpPost("SaveRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SaveRole(RoleRequestModel Request)
        {
            Request.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));

            if (Request == null)
            {
                return BadRequest("Invalid menu request.");
            }
            DataTable result = await _userManagementService.AddRole(
                Request.r_id,
                Request.role_name,
                Request.roleDescription,
                Request.Status,
                Request.CreatedBy,
                Request.Spmode
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("SearchRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchRole(RoleRequestModel obj)
        {
            DataSet result = await _userManagementService.SearchRole(
                obj.r_id,
                obj.role_name,
                obj.PageNo,
                obj.PageSize,
                obj.Status,
                obj.Spmode
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        #endregion

        #region Form Master
        [HttpPost("SaveForm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SaveForm(FormRequestModel Request)
        {
            Request.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));

            DataTable result = await _userManagementService.AddForm(
                Request.id,
                Request.menu_id,
                Request.sub_menu_id,
                Request.form_name,
                Request.from_url,
                Request.priority,
                Request.is_visible,
                Request.description,
                Request.Status,
                Request.CreatedBy,
                Request.Spmode,
                Request.form_icon
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("SearchForm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchForm(FormRequestModel obj)
        {
            DataSet result = await _userManagementService.SearchForm(
                obj.id,
                obj.name,
                obj.PageNo,
                obj.PageSize,
                obj.Status,
                obj.Spmode
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        #endregion

        #region Role Vs Form
        [HttpPost("SaveRole_vs_form")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SaveRole_vs_form(cls_role_vs_form_save obj)
        {
            obj.create_by = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));
            DataSet result = await _userManagementService.SaveRole_vs_form(
                obj.r_id,
                obj.xml,
                obj.pageno,
                obj.pagesize,
                obj.create_by,
                obj.spmode
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        #endregion

        #region Role Vs Employee
        [HttpPost("SaveRole_vs_employee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SaveRole_vs_employee(cls_role_vs_employee obj)
        {
            obj.create_by = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));
            DataSet result = await _userManagementService.SaveRole_vs_employee(
                obj.id,
                obj.xml,
                obj.pageno,
                obj.pagesize,
                obj.create_by,
                obj.spmode
            );
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        #endregion


    }
}

public class MenuRequestModel
{
    public int MId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public int ParentId { get; set; }
    public int Priority { get; set; }
    public int Status { get; set; }
    public int CreatedBy { get; set; }
    public int Spmode { get; set; }

}

public class SearchMenuRequestModel
{
    public int MId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public int PageNo { get; set; }
    public int PageSize { get; set; }
    public int Status { get; set; }
    public int Spmode { get; set; }

}

public class RoleRequestModel
{
    public int r_id { get; set; }
    public string role_name { get; set; } = string.Empty;
    public string roleDescription { get; set; } = string.Empty;
    public int Status { get; set; }
    public int CreatedBy { get; set; }
    public int Spmode { get; set; }
    public int PageNo { get; set; }
    public int PageSize { get; set; }
}

public class FormRequestModel
{
    public int id { get; set; }
    public int menu_id { get; set; }
    public int sub_menu_id { get; set; }
    public int is_visible { get; set; }
    public int priority { get; set; }
    public string from_url { get; set; } = string.Empty;
    public string form_name { get; set; } = string.Empty;
    public string name { get; set; } = string.Empty;
    public string description { get; set; } = string.Empty;
    public string form_icon { get; set; } = string.Empty;
    public int Status { get; set; }
    public int CreatedBy { get; set; }
    public int Spmode { get; set; }
    public int PageNo { get; set; }
    public int PageSize { get; set; }
}

public class cls_role_vs_form_save
{
    public int r_id { get; set; }
    public string xml { get; set; } = string.Empty;
    public int create_by { get; set; }
    public int spmode { get; set; }
    public int pageno { get; set; }
    public int pagesize { get; set; }
}

public class cls_role_vs_employee
{
    public int id { get; set; }
    public string xml { get; set; } = string.Empty;
    public int create_by { get; set; }
    public int spmode { get; set; }
    public int pageno { get; set; }
    public int pagesize { get; set; }
}
