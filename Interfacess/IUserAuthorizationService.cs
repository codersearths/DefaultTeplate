using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Interfacess
{
    public interface IUserAuthorizationService
    {
        Task<List<UserRole>> GetUserRolesAsync(int empId,int Type);
        Task<List<UserMenu>> GetUserMenusAsync(int empId, int Type);
        Task<bool> AdminRightsCheck(int empId,int spmode,string url,int Type);
        Task<bool> CheckPagePermission(int empId, int spmode, string url, int Type = 0, string permissionType = "");

    }



}
