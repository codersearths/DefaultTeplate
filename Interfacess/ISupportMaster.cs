using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Interfacess
{
    public interface ISupportMaster
    {
        Task<DataTable> FeedbackMaster(Cls_Support cls_Support);
    }
}
