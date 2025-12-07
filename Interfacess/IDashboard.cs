using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Interfacess
{
    public interface IDashboard
    {
        Task<DataSet> DashboardSearch(Cls_Dashboard cls_Dashboard);
    }
}
