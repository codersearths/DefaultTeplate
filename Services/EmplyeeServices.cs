using WebApplication1.API_Request_Model;
using WebApplication1.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Reflection.Emit;
using WebApplication1.Interfacess;

namespace WebApplication1.Services
{
    public class EmplyeeServices : IEmplyee
    {
        private readonly DatabaseContext _context;
        //private readonly IConfiguration configuration;
        private readonly string ConnectionStrings;
        IUserAuthorizationService _userAuthorizationService;
        public EmplyeeServices(DatabaseContext context, IConfiguration configuration, IUserAuthorizationService userAuthorizationService)
        {
            ConnectionStrings = configuration.GetConnectionString("DefaultConnection")
            ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
            _userAuthorizationService = userAuthorizationService;
        }

        public async Task<Employee> LoginAsync(string username, string password, int spmode = 0)
        {
            Employee? employee = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionStrings))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[pro_login]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@user_name", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@spmode", spmode);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                if (Convert.ToInt32(reader["status"]) == 0 || Convert.ToInt32(reader["status"]) == 1 || Convert.ToInt32(reader["status"]) == 2)
                                {
                                    employee = new Employee
                                    {
                                        EId = Convert.ToInt32(reader["e_id"]),
                                        EmpName = reader["emp_name"].ToString() ?? "",
                                        ECode = reader["e_code"].ToString() ?? "",
                                        EImage = reader["e_image"].ToString() ?? "",
                                        EMobileNo = reader["e_mobileno"].ToString() ?? "",
                                        EEmail = reader["e_email"].ToString() ?? "",
                                        e_password = reader["e_password"].ToString() ?? "",
                                        status = Convert.ToInt32(reader["status"]),
                                        org_id = Convert.ToInt32(reader["org_id"]),
                                        TwoFactorAuth = Convert.ToInt32(reader["TwoFactorAuth"])
                                    };
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while logging in.", ex);
            }

            return employee!;
        }
        public Task<Emplyee> GetUserDetailsAsync(
    int? userId = null,
    string? email = null,
    string? isAdmin = null,
    List<EmployeeRole> roles = null)
        {
            var employee = new Emplyee
            {
                e_id = userId ?? 0,
                Email = email ?? "default@example.com",
                Name = isAdmin ?? "CodersEarths",
                RegistrationDate = DateTime.UtcNow,
                UserRoles = roles
            };

            return Task.FromResult(employee);
        }




        public Task<string> UpdateRefreshToken(Emplyee emplyee, string? refreshToken, long tokenValidityMinutes)
        {
            return Task.FromResult(refreshToken + "," + tokenValidityMinutes);
        }
    }

}
