using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class PackageMasterServices:IPackageMaster
    {
        private readonly string _connectionString;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;
        public PackageMasterServices(DatabaseContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                       ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
        }

        public async Task<DataTable> AddSearchPackageMaster(Cls_PackageMaster cls_PackageMaster)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[Package].[Proc_PackageMaster]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PackageId", cls_PackageMaster.PackageId);
                        cmd.Parameters.AddWithValue("@PackageName", cls_PackageMaster.PackageName);
                        cmd.Parameters.AddWithValue("@PackageDuration", cls_PackageMaster.PackageDuration);
                        cmd.Parameters.AddWithValue("@PackageStatus", cls_PackageMaster.Status);
                        cmd.Parameters.AddWithValue("@CreatedBy", cls_PackageMaster.CreatedBy);
                        cmd.Parameters.AddWithValue("@Is_default", cls_PackageMaster.Is_Default);
                        cmd.Parameters.AddWithValue("@Packade_Desc", cls_PackageMaster.PackageDescription);
                        cmd.Parameters.AddWithValue("@Spmode", cls_PackageMaster.Spmode);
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

        public async Task<DataTable> RoleVsPackage(Cls_Role_Vs_Package cls_Role_Vs_Package)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[Package].[proc_role_vs_package]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@xml", cls_Role_Vs_Package.xml);
                        cmd.Parameters.AddWithValue("@create_by", cls_Role_Vs_Package.create_by);
                        cmd.Parameters.AddWithValue("@spmode", cls_Role_Vs_Package.spmode);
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
    }
}
