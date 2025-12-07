using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Controllers.Support
{
    [Authorize]
    [SessionCheck]
    [Route("Support/api/[controller]")]
    [ApiController]
    public class FeedbackMasterController : ControllerBase
    {
        private readonly ISupportMaster _supportMaster;
        private readonly IWebHostEnvironment _env;
        public FeedbackMasterController(ISupportMaster supportMaster, IWebHostEnvironment env)
        {
            _supportMaster = supportMaster;
            _env = env;
        }

        [AuthorizeFormAccess("FeedbackMaster", "Create")]
        [HttpPost("AddFeedback")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddFeedback(Cls_Support cls_Support)
        {
            cls_Support.CreateBy = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataTable result = await _supportMaster.FeedbackMaster(cls_Support);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [AuthorizeFormAccess("FeedbackMaster", "View")]
        [HttpPost("FeedbackReport")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> FeedbackReport(Cls_Support cls_Support)
        {
            cls_Support.CreateBy = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataTable result = await _supportMaster.FeedbackMaster(cls_Support);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
    }
}
