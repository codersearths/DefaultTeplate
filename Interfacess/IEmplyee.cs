using WebApplication1.API_Request_Model;
using WebApplication1.Models;
using System.Data;

namespace WebApplication1.Interfacess
{
    public interface IEmplyee
    {
        //DataTable Login(string username, string password, int spmode);
        Task<Employee> LoginAsync(string username, string password, int spmode = 0);
        Task<Emplyee> GetUserDetailsAsync(int? userId, string? email = null, string? isAdmin = null,List<EmployeeRole> Role=null);

        Task<string> UpdateRefreshToken(Emplyee emplyee, string refreshToken, long tokenValidityMinutes);
    }
}
