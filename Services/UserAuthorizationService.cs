using WebApplication1.Interfacess;
using WebApplication1.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.Emit;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WebApplication1.Services
{
    public class UserAuthorizationService : IUserAuthorizationService
    {
        private readonly string _connectionString;

        public UserAuthorizationService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
        }

        public async Task<List<UserRole>> GetUserRolesAsync(int empId,int Type)
        {
            var roles = new List<UserRole>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("UserManagement.pro_user_authrization_check", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emp_id", empId);
                cmd.Parameters.AddWithValue("@spmode", 0);
                cmd.Parameters.AddWithValue("@Type", Type);
                await conn.OpenAsync();
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        roles.Add(new UserRole
                        {
                            RoleId = Convert.ToInt32(reader["r_id"]),
                            RoleName = reader["r_name"].ToString() ?? "",
                            IsVisible = Convert.ToBoolean(reader["is_visible"])
                        });
                    }
                }
            }
            return roles;
        }

        public async Task<List<UserMenu>> GetUserMenusAsync(int empId,int Type=0)
        {

            var menus = new List<UserMenu>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("UserManagement.pro_user_authrization_check", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@emp_id", empId);
                    cmd.Parameters.AddWithValue("@spmode", 1);
                    cmd.Parameters.AddWithValue("@Type", Type);
                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            menus.Add(new UserMenu
                            {
                                MenuId = Convert.ToInt32(reader["m_id"]),
                                MenuName = reader["m_name"].ToString() ?? "",
                                ParentId = reader["parent_id"] != DBNull.Value ? Convert.ToInt32(reader["parent_id"]) : null,
                                MenuPriority = Convert.ToInt32(reader["m_priority"]),
                                url = reader["url"].ToString() ?? "",
                                form_icon = reader["form_icon"].ToString() ?? ""
                            });
                        }
                    }
                }
               return BuildMenuTree(menus);
            }
            catch (Exception ex)
            {
                string ex_ = ex.ToString();
            }
            return menus;
        }

        
        public List<UserMenu> BuildMenuTree(List<UserMenu> menus, int parentId = 0)
        {
            return menus
                .Where(m => m.ParentId == parentId)
                .OrderBy(m => m.MenuPriority)
                .Select(m => new UserMenu
                {
                    MenuId = m.MenuId,
                    MenuName = m.MenuName,
                    ParentId = m.ParentId,
                    MenuPriority = m.MenuPriority,
                    url = m.url,
                    form_icon = m.form_icon,
                    Children = BuildMenuTree(menus, m.MenuId)
                })
                .ToList();
        }

        public async Task<bool> AdminRightsCheck(int empId, int spmode, string url,int Type=0)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[pro_user_authrization_check]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@emp_id", empId);
                        cmd.Parameters.AddWithValue("@spmode", 3);
                        cmd.Parameters.AddWithValue("@Url", url);
                        cmd.Parameters.AddWithValue("@Type", Type);
                        var result = cmd.ExecuteScalar();
                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return false;
        }

        public async Task<bool> CheckPagePermission(int empId, int spmode, string url, int type = 0, string permissionType = "")
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("[UserManagement].[pro_user_authrization_check]", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emp_id", empId);
                cmd.Parameters.AddWithValue("@spmode", spmode);
                cmd.Parameters.AddWithValue("@Url", url ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Type", type);
                await conn.OpenAsync(); 
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        string permission = permissionType?.ToLower() ?? "";

                        return permission switch
                        {
                            "create" => Convert.ToInt32(reader["create_access"]) == 1,
                            "read" or "view" => Convert.ToInt32(reader["read_access"]) == 1,
                            "update" => Convert.ToInt32(reader["upload_access"]) == 1,
                            "delete" => Convert.ToInt32(reader["delete_access"]) == 1,
                            "upload" => Convert.ToInt32(reader["upload_access"]) == 1,
                            "download" => Convert.ToInt32(reader["download_access"]) == 1,
                            _ => false
                        };
                    }
                }
            }
            return false;
        }
    }

}
