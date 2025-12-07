using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class UtilityServices: IUtility
    {
        private readonly string _connectionString;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;

        public UtilityServices(DatabaseContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
        }
        public async Task<DataSet> CommonDropDown(Cls_CommonDropDown cls_CommonDrop)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("proc_common_dropdown", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Spmode", cls_CommonDrop.Spmode);
                        cmd.Parameters.AddWithValue("@Org_id", cls_CommonDrop.Org_id);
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
