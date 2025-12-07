using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class LogService : ILog
    {
        private readonly string _connectionString;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;

        public LogService(DatabaseContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
        }
        public async Task<DataSet> LogsInfo(Cls_Logs cls_Logs)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("Logs.Proc_LogsMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@error_message", cls_Logs.error_message);
                        cmd.Parameters.AddWithValue("@type", cls_Logs.type);
                        cmd.Parameters.AddWithValue("@spmode", cls_Logs.spmode);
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

    }
}
