using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrgRegistrationMasterController : ControllerBase
    {
        private readonly IOrgRegistration _iorgregistration;
        private readonly IUtility _utilityServices;
        private readonly IWebHostEnvironment _env;
        public OrgRegistrationMasterController(IOrgRegistration iorgregistrationservices, IUtility _utility, IWebHostEnvironment env)
        {
            _iorgregistration = iorgregistrationservices;
            _utilityServices = _utility;
            _env = env;
        }

        #region Org Registration Master
        [HttpPost("Registration")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Registration(RegistrationMaster cls_registrationMaster)
        {
            DataTable result = await _iorgregistration.Registration(cls_registrationMaster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        #endregion
        #region  Otp Verification
        [HttpPost("VerifyOtp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> VerifyOtp(VerifyOtp cls_verifyOtp)
        {
            DataTable result = await _iorgregistration.VerifyOtp(cls_verifyOtp);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [HttpPost("ResendOtp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ResendOtp(VerifyOtp cls_verifyOtp)
        {
            DataTable result = await _iorgregistration.VerifyOtp(cls_verifyOtp);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [Authorize]
        [SessionCheck]
        [HttpPost("GetAccountDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAccountDetails(RegistrationMaster cls_registrationMaster)
        {
            if (cls_registrationMaster == null)
            {
                return BadRequest("Invalid request.");
            }
            cls_registrationMaster.Org_Id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataTable result = await _iorgregistration.Registration(cls_registrationMaster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        [Authorize]
        [SessionCheck]
        [HttpPost("UpdateAccountDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAccountDetails(RegistrationMaster cls_registrationMaster)
        {
            if (cls_registrationMaster == null)
            {
                return BadRequest("Invalid request.");
            }
            cls_registrationMaster.Org_Id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataTable result = await _iorgregistration.Registration(cls_registrationMaster);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("UpdatePassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdatePassword(Cls_UpdateEmailPassword cls_UpdateEmailPassword)
        {
            if (cls_UpdateEmailPassword == null)
            {
                return BadRequest("Invalid request.");
            }
            cls_UpdateEmailPassword.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataTable result = await _iorgregistration.UpdateEmailAndPassword(cls_UpdateEmailPassword);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("UpdateEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmail(Cls_UpdateEmailPassword cls_UpdateEmailPassword)
        {
            if (cls_UpdateEmailPassword == null)
            {
                return BadRequest("Invalid request.");
            }
            cls_UpdateEmailPassword.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataTable result = await _iorgregistration.UpdateEmailAndPassword(cls_UpdateEmailPassword);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("GetOtpForEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOtpForEmail(Cls_UpdateEmailPassword cls_UpdateEmailPassword)
        {
            if (cls_UpdateEmailPassword == null)
            {
                return BadRequest("Invalid request.");
            }
            cls_UpdateEmailPassword.OrgId = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataTable result = await _iorgregistration.UpdateEmailAndPassword(cls_UpdateEmailPassword);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("VerifyEmailOtp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> VerifyEmailOtp(VerifyOtp cls_verifyOtp)
        {
            cls_verifyOtp.Org_Id = Convert.ToInt32(HttpContext.Session.GetInt32("org_id"));
            DataTable result = await _iorgregistration.VerifyOtp(cls_verifyOtp);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }

        [HttpPost("GetOrgDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOrgDetails(Cls_GetOrgnaziationDetails cls_GetOrgnaziationDetails)
        {
            DataTable result = await _iorgregistration.GetOrganization_MemberDetails(cls_GetOrgnaziationDetails);
            string jsonResult = JsonConvert.SerializeObject(result);
            return Ok(jsonResult);
        }
        #endregion

        [HttpPost("GetCountry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCountry([FromBody] Cls_CommonDropDown cls_CommonDrop)
        {
            try
            {
                DataSet result = await _utilityServices.CommonDropDown(cls_CommonDrop);
                return Ok(JsonConvert.SerializeObject(result));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error");
            }
        }
    }
}
