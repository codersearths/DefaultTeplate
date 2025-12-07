using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.Emit;
using WebApplication1.Interfacess;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class RegistrationMasterServices:IOrgRegistration
    {
        private readonly string _connectionString;
        private readonly DatabaseContext _context;
        private readonly IConfiguration _configuration;

        public RegistrationMasterServices(DatabaseContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("DefaultConnection", "Connection string is missing in configuration.");
            _context = context;
        }
        public async Task<DataTable> Registration(RegistrationMaster cls_registrationMaster)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[organization].[Proc_OrganizationMAster]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Org_Id", cls_registrationMaster.Org_Id);
                        cmd.Parameters.AddWithValue("@Org_Name", cls_registrationMaster.Org_Name);
                        cmd.Parameters.AddWithValue("@AccountHolderName", cls_registrationMaster.AccountHolderName);
                        cmd.Parameters.AddWithValue("@Email_ID", cls_registrationMaster.Email_ID);
                        cmd.Parameters.AddWithValue("@MobileNo", cls_registrationMaster.MobileNo);
                        cmd.Parameters.AddWithValue("@ISDCode", cls_registrationMaster.ISDCode);
                        cmd.Parameters.AddWithValue("@TwoFactorAuth", cls_registrationMaster.TwoFactorAuth);
                        cmd.Parameters.AddWithValue("@Password", cls_registrationMaster.Password);
                        cmd.Parameters.AddWithValue("@Status", cls_registrationMaster.Status);
                        cmd.Parameters.AddWithValue("@spmode", cls_registrationMaster.Spmode);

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

        public async Task<DataTable> VerifyOtp(VerifyOtp cls_verifyOtp)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[organization].[Proc_Verify_Otp]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Org_Id", cls_verifyOtp.Org_Id);
                        cmd.Parameters.AddWithValue("@Org_Member_Id", cls_verifyOtp.Org_Member_Id);
                        cmd.Parameters.AddWithValue("@Email_Id", cls_verifyOtp.Email_ID);
                        cmd.Parameters.AddWithValue("@OTP", cls_verifyOtp.Otp);
                        cmd.Parameters.AddWithValue("@SpMode", cls_verifyOtp.Spmode);
                        cmd.Parameters.AddWithValue("@Password", cls_verifyOtp.Password);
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
        public async Task<DataTable> GetOrganization_MemberDetails(Cls_GetOrgnaziationDetails cls_GetOrgnaziationDetails)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[organization].[Proc_OrganizationReportMAster]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@fromdate", cls_GetOrgnaziationDetails.fromdate);
                        cmd.Parameters.AddWithValue("@todate", cls_GetOrgnaziationDetails.todate);
                        cmd.Parameters.AddWithValue("@status", cls_GetOrgnaziationDetails.status);
                        cmd.Parameters.AddWithValue("@OrgId", cls_GetOrgnaziationDetails.OrgId);
                        cmd.Parameters.AddWithValue("@Spmode", cls_GetOrgnaziationDetails.Spmode);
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
        public async Task<DataTable> UpdateEmailAndPassword(Cls_UpdateEmailPassword cls_UpdateEmailPassword)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("[organization].[Proc_UpdatePasswordAndEmail]", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EmailId", cls_UpdateEmailPassword.EmailId);
                        cmd.Parameters.AddWithValue("@OldPassword", cls_UpdateEmailPassword.OldPassword);
                        cmd.Parameters.AddWithValue("@NewPassword", cls_UpdateEmailPassword.NewPassword);
                        cmd.Parameters.AddWithValue("@OrgId", cls_UpdateEmailPassword.OrgId);
                        cmd.Parameters.AddWithValue("@Spmode", cls_UpdateEmailPassword.Spmode);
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

        public async Task<DataSet> GetDeviceDetailsAndLogs(Cls_GetLogAndDevice cls_GetLogAndDevice)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("logs.proc_SearchlogMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Empid", cls_GetLogAndDevice.Empid);
                        cmd.Parameters.AddWithValue("@Org_id", cls_GetLogAndDevice.Org_id);
                        cmd.Parameters.AddWithValue("@Category", cls_GetLogAndDevice.Category);
                        cmd.Parameters.AddWithValue("@Spmode", cls_GetLogAndDevice.Spmode);
                        cmd.Parameters.AddWithValue("@Type", cls_GetLogAndDevice.Type);
                        cmd.Parameters.AddWithValue("@fromdate", cls_GetLogAndDevice.fromdate);
                        cmd.Parameters.AddWithValue("@todate", cls_GetLogAndDevice.todate);
                        cmd.Parameters.AddWithValue("@pageno", cls_GetLogAndDevice.pageno);
                        cmd.Parameters.AddWithValue("@pagesize", cls_GetLogAndDevice.pagesize);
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

        public async Task<DataSet> GetDeviceDetailsAccount(Cls_GetDeviceDetailsInAccount cls_GetLogAndDevice)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("logs.proc_SearchlogMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Empid", cls_GetLogAndDevice.Empid);
                        cmd.Parameters.AddWithValue("@Org_id", cls_GetLogAndDevice.Org_id);
                        cmd.Parameters.AddWithValue("@Category", cls_GetLogAndDevice.Category);
                        cmd.Parameters.AddWithValue("@Spmode", cls_GetLogAndDevice.Spmode);
                        cmd.Parameters.AddWithValue("@Type", cls_GetLogAndDevice.Type);
                        cmd.Parameters.AddWithValue("@fromdate", cls_GetLogAndDevice.fromdate);
                        cmd.Parameters.AddWithValue("@todate", cls_GetLogAndDevice.todate);
                        cmd.Parameters.AddWithValue("@pageno", cls_GetLogAndDevice.pageno);
                        cmd.Parameters.AddWithValue("@pagesize", cls_GetLogAndDevice.pagesize);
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
