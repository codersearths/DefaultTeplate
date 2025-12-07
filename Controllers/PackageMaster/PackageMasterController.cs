using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers.PackageMaster
{
    [Authorize]
    [SessionCheck]
    [Route("PackageMaster/api/[controller]")]
    [ApiController]
    public class PackageMasterController : ControllerBase
    {
        private readonly IPackageMaster _packageMaster;
        private readonly IWebHostEnvironment _env;
        public PackageMasterController(IPackageMaster packageMaster, IWebHostEnvironment env)
        {
            _packageMaster = packageMaster;
            _env = env;
        }

        [HttpPost("SavePackageMaster")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SavePackageMaster(Cls_PackageMaster cls_PackageMaster)
        {
            cls_PackageMaster.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));

            if (cls_PackageMaster == null)
            {
                return BadRequest("Invalid Package request.");
            }
            DataTable result = await _packageMaster.AddSearchPackageMaster(cls_PackageMaster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("BindPackageMaster")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BindPackageMaster(Cls_PackageMaster cls_PackageMaster)
        {
            cls_PackageMaster.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));

            if (cls_PackageMaster == null)
            {
                return BadRequest("Invalid Package request.");
            }
            DataTable result = await _packageMaster.AddSearchPackageMaster(cls_PackageMaster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("EditPackage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EditPackage(Cls_PackageMaster cls_PackageMaster)
        {
            cls_PackageMaster.CreatedBy = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));

            if (cls_PackageMaster == null)
            {
                return BadRequest("Invalid Package request.");
            }
            DataTable result = await _packageMaster.AddSearchPackageMaster(cls_PackageMaster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("RoleVsPackage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RoleVsPackage(Cls_Role_Vs_Package cls_Role_Vs_Package)
        {
            cls_Role_Vs_Package.create_by = Convert.ToInt32(HttpContext.Session.GetInt32("EmpId"));

            if (cls_Role_Vs_Package == null)
            {
                return BadRequest("Invalid Package request.");
            }
            DataTable result = await _packageMaster.RoleVsPackage(cls_Role_Vs_Package);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
    }
}
