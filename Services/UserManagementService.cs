using WebApplication1.API_Request_Model;
using WebApplication1.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Reflection.Emit;
using WebApplication1.Interfacess;

namespace WebApplication1.Services
{
    public class UserManagementService : IUserManagement
    {
        private readonly string _connectionString;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;
        public UserManagementService(DatabaseContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                       ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
        }
        public async Task<DataTable> AddMenu(int m_id, string menu_name, int parent_id, int priority, int status,int created_by,int spmode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[proc_menu_master]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@m_id", m_id);
                        cmd.Parameters.AddWithValue("@m_name", menu_name);
                        cmd.Parameters.AddWithValue("@parent_id", parent_id);
                        cmd.Parameters.AddWithValue("@m_priority", priority);
                        cmd.Parameters.AddWithValue("@m_status", status);
                        cmd.Parameters.AddWithValue("@m_create_by", created_by);
                        cmd.Parameters.AddWithValue("@spmode", spmode);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return dt;
        }

        public async Task<DataSet> SearchMenu(int m_id, string menu_name, int page_no, int page_size, int status, int spmode)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[pro_menu_mater_search]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@menu_id", m_id);
                        cmd.Parameters.AddWithValue("@menu_name", menu_name);
                        cmd.Parameters.AddWithValue("@pageno", page_no);
                        cmd.Parameters.AddWithValue("@pagesize", page_size);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@sp_mode", spmode);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return ds;
        }

        #region Role Master
        public async Task<DataTable> AddRole(int r_id, string role_name, string description, int status, int created_by, int spmode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[proc_role_master]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@r_id", r_id);
                        cmd.Parameters.AddWithValue("@r_name", role_name);
                        cmd.Parameters.AddWithValue("@r_status", status);
                        cmd.Parameters.AddWithValue("@r_desc", description);
                        cmd.Parameters.AddWithValue("@r_create_by", created_by);
                        cmd.Parameters.AddWithValue("@spmode", spmode);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return dt;
        }

        public async Task<DataSet> SearchRole(int r_id, string role_name, int page_no, int page_size, int status, int spmode)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[pro_Role_mater_search]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@r_id", r_id);
                        cmd.Parameters.AddWithValue("@r_name", role_name);
                        cmd.Parameters.AddWithValue("@pageno", page_no);
                        cmd.Parameters.AddWithValue("@pagesize", page_size);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@sp_mode", spmode);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return ds;
        }
        #endregion

        #region Form Master
        public async Task<DataTable> AddForm(int id, int menu_id, int sub_menu_id, string form_name, string from_url, int priority, int is_visible,
        string description, int status, int created_by, int spmode,string form_icon)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[proc_form_master]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@f_id", id);
                        cmd.Parameters.AddWithValue("@m_id", menu_id);
                        cmd.Parameters.AddWithValue("@m_parant_id", sub_menu_id);
                        cmd.Parameters.AddWithValue("@f_name", form_name);
                        cmd.Parameters.AddWithValue("@f_url", from_url);
                        cmd.Parameters.AddWithValue("@f_prority", priority);
                        cmd.Parameters.AddWithValue("@is_visible", is_visible);
                        cmd.Parameters.AddWithValue("@f_status", status);
                        cmd.Parameters.AddWithValue("@f_desc", description);
                        cmd.Parameters.AddWithValue("@f_create_by", created_by);
                        cmd.Parameters.AddWithValue("@spmode", spmode);
                        cmd.Parameters.AddWithValue("@form_icon", form_icon);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return dt;
        }

        public async Task<DataSet> SearchForm(int id, string form_name, int page_no, int page_size, int status, int spmode)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[pro_Form_mater_search]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@name", form_name);
                        cmd.Parameters.AddWithValue("@pageno", page_no);
                        cmd.Parameters.AddWithValue("@pagesize", page_size);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@sp_mode", spmode);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return ds;
        }
        #endregion

        #region Role vs Form 
        public async Task<DataSet> SaveRole_vs_form(int id, string xml, int page_no, int page_size, int create_by, int spmode)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[proc_role_vs_form_master]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@r_id", id);
                        cmd.Parameters.AddWithValue("@xml", xml);
                        cmd.Parameters.AddWithValue("@create_by", create_by);
                        cmd.Parameters.AddWithValue("@pageno", page_no);
                        cmd.Parameters.AddWithValue("@pagesize", page_size);
                        cmd.Parameters.AddWithValue("@spmode", spmode);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return ds;
        }
        #endregion

        #region Role vs Employee 
        public async Task<DataSet> SaveRole_vs_employee(int id, string xml, int page_no, int page_size, int create_by, int spmode)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[UserManagement].[proc_role_vs_employee]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@xml", xml);
                        cmd.Parameters.AddWithValue("@create_by", create_by);
                        cmd.Parameters.AddWithValue("@pageno", page_no);
                        cmd.Parameters.AddWithValue("@pagesize", page_size);
                        cmd.Parameters.AddWithValue("@spmode", spmode);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
            }
            return ds;
        }

        public Task<DataSet> BindDropDown(int id, int spmode)
        {
            throw new NotImplementedException();
        }
        #endregion

    }
}
