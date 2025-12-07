using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class Org_MemberMasterServices:IOrg_Member
    {

        private readonly string _connectionString;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;

        public Org_MemberMasterServices(DatabaseContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
        }
        public async Task<DataSet> Org_MemberMaster(Cls_Org_MemberMster cls_Org_Member)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("[organization].[Proc_MemberMaster]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Member_ID", cls_Org_Member.Member_ID);
                        cmd.Parameters.AddWithValue("@OrgId", cls_Org_Member.OrgId);
                        cmd.Parameters.AddWithValue("@Member_Name", cls_Org_Member.Member_Name);
                        cmd.Parameters.AddWithValue("@Member_Email_ID", cls_Org_Member.Member_Email_ID);
                        cmd.Parameters.AddWithValue("@Role_Id", cls_Org_Member.Role_Id);
                        cmd.Parameters.AddWithValue("@Password", cls_Org_Member.Password);
                        cmd.Parameters.AddWithValue("@Status", cls_Org_Member.Status);
                        cmd.Parameters.AddWithValue("@IS_Deleted", cls_Org_Member.IS_Deleted);
                        cmd.Parameters.AddWithValue("@xml", cls_Org_Member.xml);
                        cmd.Parameters.AddWithValue("@Spmode", cls_Org_Member.Spmode);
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
