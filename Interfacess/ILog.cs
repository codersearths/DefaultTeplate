using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Interfacess
{
    public interface ILog
    {
        Task<DataSet> LogsInfo(Cls_Logs cls_Logs);
    }
}
