using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Interfacess
{
    public interface IPackageMaster
    {
        Task<DataTable> AddSearchPackageMaster(Cls_PackageMaster cls_PackageMaster);
        Task<DataTable> RoleVsPackage(Cls_Role_Vs_Package cls_Role_Vs_Package);
    }
}
