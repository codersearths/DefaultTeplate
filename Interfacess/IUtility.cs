using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Interfacess
{
    public interface IUtility
    {
        Task<DataSet> CommonDropDown(Cls_CommonDropDown cls_CommonDrop);
    }
}
