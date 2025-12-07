using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class SupportMasterServices : ISupportMaster
    {
        private readonly string _connectionString;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;

        public SupportMasterServices(DatabaseContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
        }
        public async Task<DataTable> FeedbackMaster(Cls_Support cls_Support)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[support].[Proc_FeedackMaster]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FeedBackId", cls_Support.FeedBackId);
                        cmd.Parameters.AddWithValue("@FeedBAckSubject", cls_Support.FeedBAckSubject);
                        cmd.Parameters.AddWithValue("@FeedBackDescription", cls_Support.FeedBackDescription);
                        cmd.Parameters.AddWithValue("@CreateBy", cls_Support.CreateBy);
                        cmd.Parameters.AddWithValue("@Spmode", cls_Support.Spmode);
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
