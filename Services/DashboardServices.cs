using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class DashboardServices : IDashboard
    {
        private readonly string _connectionString;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;

        public DashboardServices(DatabaseContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
        }
        public async Task<DataSet> DashboardSearch(Cls_Dashboard cls_Dashboard)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("dashboard.proc_dashboard_search", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@org_id", cls_Dashboard.org_id);
                        cmd.Parameters.AddWithValue("@emp_id", cls_Dashboard.emp_id);
                        cmd.Parameters.AddWithValue("@type", cls_Dashboard.type);
                        cmd.Parameters.AddWithValue("@days", cls_Dashboard.days);
                        cmd.Parameters.AddWithValue("@spmode", cls_Dashboard.spmode);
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
