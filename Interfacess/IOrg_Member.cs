using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Interfacess
{
    public interface IOrg_Member
    {
        Task<DataSet> Org_MemberMaster(Cls_Org_MemberMster cls_Org_Member);
    }
}
