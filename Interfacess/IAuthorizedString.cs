using System.Data;
using WebApplication1.Models;
namespace WebApplication1.Interfacess
{
    public interface IAuthorizedString
    {
       bool IsUserValid(string username);
    }
}
