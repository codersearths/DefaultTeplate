using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Net.Http;
using WebApplication1.API_Request_Model;
using WebApplication1.Controllers;
using WebApplication1.Interfacess;
using WebApplication1.Models;
using WebApplication1.Services;
using MyLoginRequest = WebApplication1.API_Request_Model.LoginRequest;

namespace WebApplication1.Controllers
{
    [Route("UserManagement/api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmplyee _iemplyee;
        private readonly IOrgRegistration _iorgregistration;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IUserAuthorizationService _userAuthorizationService;

        public EmployeeController(IEmplyee iemplyee, IJwtTokenService jwtTokenService, IOrgRegistration iorgregistrationservices, IUserAuthorizationService userAuthorizationService)
        {
            _iemplyee = iemplyee;
            _iorgregistration = iorgregistrationservices;
            _jwtTokenService = jwtTokenService;
            _userAuthorizationService = userAuthorizationService;

        }


        [HttpPost("Login")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Employee))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login([FromBody] MyLoginRequest loginRequest)
        {
            try
            {
                VerifyOtp obj_verify = new VerifyOtp();
                obj_verify.Email_ID = loginRequest.user_name;
                obj_verify.Otp = loginRequest.otp;
                obj_verify.Password = loginRequest.password;
                if (obj_verify.Otp == 0)
                {
                    obj_verify.Spmode = 3;
                }
                else
                {
                    obj_verify.Spmode = 1;
                }
                DataTable dt = await _iorgregistration.VerifyOtp(obj_verify);
                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt32(dt.Rows[0]["Status"]) == 2)
                    {
                        return Ok(new
                        {
                            TwoFactorAuth = Convert.ToInt32(dt.Rows[0]["TwoFactorAuth"]),
                            type = 0,
                            Token = "",
                            RefreshToken = "",
                            msg = dt.Rows[0]["msg"].ToString()
                        });
                    }
                    else if (Convert.ToInt32(dt.Rows[0]["Status"]) == 1)
                    {
                        return Ok(new
                        {
                            TwoFactorAuth = Convert.ToInt32(dt.Rows[0]["TwoFactorAuth"]),
                            type = 0,
                            Token = "",
                            RefreshToken = "",
                            msg = dt.Rows[0]["msg"].ToString()
                        });
                    }
                    else
                    {
                        var employee = await _iemplyee.LoginAsync(loginRequest.user_name, loginRequest.password, 0);

                        if (employee != null)
                        {

                            var roles = await _userAuthorizationService.GetUserRolesAsync(employee.EId, employee.status);

                            List<UserRoles> userRolesList = new List<UserRoles>();

                            foreach (var item in roles)
                            {
                                userRolesList.Add(new UserRoles
                                {
                                    RoleId = item.RoleId,
                                    RoleName = item.RoleName
                                });
                            }

                            employee.UserRoles = userRolesList;

                            foreach (var item in roles)
                            {
                                employee.ApplicationRoleName.Add(item.RoleName);
                                employee.RoleId.Add(item.RoleId);
                            }

                            var emp = new Emplyee
                            {
                                ApplicationRoleName = string.Join(",", employee.ApplicationRoleName),
                                Email = employee.EEmail,
                                Name = employee.EmpName,
                                e_id = employee.EId,
                                status = employee.status,
                                org_id = employee.org_id,
                                UserRoles = employee.UserRoles.Select(r => new EmployeeRole
                                {
                                    RoleID = r.RoleId,
                                    RoleName = r.RoleName,
                                    UserID = employee.EId,
                                }).ToList()
                            };

                            var menus = await _userAuthorizationService.GetUserMenusAsync(employee.EId, employee.status);

                            var clientIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                            ManageLoginUserInfo._SetCookiesSession(HttpContext, employee, loginRequest, JsonConvert.SerializeObject(menus));

                            var token = await _jwtTokenService.GenerateJwtToken(emp);
                            var refreshToken = await _jwtTokenService.GenerateRefreshToken(emp);

                            ManageLoginUserInfo._AddTokentoCookies(HttpContext, token);
                            return Ok(new
                            {
                                TwoFactorAuth = 0,
                                type = employee.type,
                                Token = token,
                                RefreshToken = refreshToken,
                                msg = "Loging Successfully!..."
                            });
                        }
                        else
                        {
                            return NotFound(new { message = "Invalid credentials!.." });
                        }
                    }
                }
                else
                {
                    return BadRequest(new { message = "Invalid OTP. Please try again." });
                }
            }
            catch (Exception ex)
            {
                string _ex = ex.Message;
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [Authorize(Policy = "RefreshPolicy")]
        [HttpPost("RefreshToken")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.RefreshToken))
                {
                    return BadRequest("Refresh token is required.");
                }
                var (success, token) = await _jwtTokenService.RefreshAccessToken(request.RefreshToken);
                if (success)
                {
                    return Ok(new { accessToken = token, message = "Regenerate Token Successfully." });
                }
                else
                {
                    return StatusCode(500, "Internal server error");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
