using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Controllers.Org_MemberMaster
{
    [Authorize]
    [SessionCheck]
    [Route("Org_MemberMaster/api/[controller]")]
    [ApiController]
    public class Org_MemberMasterController : ControllerBase
    {
        private readonly IOrg_Member _org_Member;
        private readonly IWebHostEnvironment _env;
        public Org_MemberMasterController(IOrg_Member org_Member, IWebHostEnvironment env)
        {
            _org_Member = org_Member;
            _env = env;
        }
        [AuthorizeFormAccess("Team", "Create")]
        [HttpPost("AddTeamMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddTeamMember(Cls_Org_MemberMster cls_Org_MemberMster)
        {
            cls_Org_MemberMster.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataSet result = await _org_Member.Org_MemberMaster(cls_Org_MemberMster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [AuthorizeFormAccess("Team", "Create")]
        [HttpPost("UpdateTeamMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateTeamMember(Cls_Org_MemberMster cls_Org_MemberMster)
        {
            cls_Org_MemberMster.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataSet result = await _org_Member.Org_MemberMaster(cls_Org_MemberMster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [AuthorizeFormAccess("Team", "Delete")]
        [HttpPost("DeleteTeamMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteTeamMember(Cls_Org_MemberMster cls_Org_MemberMster)
        {
            cls_Org_MemberMster.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataSet result = await _org_Member.Org_MemberMaster(cls_Org_MemberMster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }


        [AuthorizeFormAccess("Team", "Create")]
        [HttpPost("ChangeStatusTeamMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeStatusTeamMember(Cls_Org_MemberMster cls_Org_MemberMster)
        {cls_Org_MemberMster.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataSet result = await _org_Member.Org_MemberMaster(cls_Org_MemberMster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [AuthorizeFormAccess("Team", "Create")]
        [HttpPost("EditTeamMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EditTeamMember(Cls_Org_MemberMster cls_Org_MemberMster)
        {cls_Org_MemberMster.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataSet result = await _org_Member.Org_MemberMaster(cls_Org_MemberMster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [AuthorizeFormAccess("Team", "View")]
        [HttpPost("GetTeamMemberDetatils")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTeamMemberDetatils(Cls_Org_MemberMster cls_Org_MemberMster)
        {cls_Org_MemberMster.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataSet result = await _org_Member.Org_MemberMaster(cls_Org_MemberMster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [AuthorizeFormAccess("Team", "View")]
        [HttpPost("GetRoleTeamMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRoleTeamMember(Cls_Org_MemberMster cls_Org_MemberMster)
        {
            DataSet result = await _org_Member.Org_MemberMaster(cls_Org_MemberMster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

    }
}
