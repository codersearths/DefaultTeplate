using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Interfacess
{
    public interface IOrgRegistration
    {
        Task<DataTable> Registration(RegistrationMaster cls_registrationMaster);
        Task<DataTable> VerifyOtp(VerifyOtp verifyOtp);
        Task<DataTable> GetOrganization_MemberDetails(Cls_GetOrgnaziationDetails cls_GetOrgnaziationDetails);
        Task<DataTable> UpdateEmailAndPassword(Cls_UpdateEmailPassword cls_UpdateEmailPassword);
        Task<DataSet> GetDeviceDetailsAndLogs(Cls_GetLogAndDevice cls_GetLogAndDevice);
        Task<DataSet> GetDeviceDetailsAccount(Cls_GetDeviceDetailsInAccount cls_GetLogAndDevice);
    }
}
