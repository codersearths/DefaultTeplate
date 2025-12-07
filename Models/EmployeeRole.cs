using Microsoft.Exchange.WebServices.Data;
using WebApplication1.Models;

namespace WebApplication1.Models
{
    public class EmployeeRole : ICloneable
    {
        #region Constructor

        public EmployeeRole() { }

        public EmployeeRole(int userID, int roleID,string roleName, int branchId)
        {
            UserID = userID;
            RoleID = roleID;
            RoleName = roleName;
            BranchId = branchId;
        }

        public EmployeeRole(EmployeeRole source, string roleName,int branchId)
        {
            UserID = source.UserID;
            RoleID = source.RoleID;
            RoleName = roleName;
            BranchId = branchId;    
        }

        #endregion

        #region Properties

        public int BranchId { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }

        public Emplyee? User { get; set; }  
        public EmployeeRole? Role { get; set; } 

        #endregion

        #region Clone

        public object Clone()
        {
            return new EmployeeRole(UserID, RoleID,RoleName, BranchId);
        }

        public override string ToString()
        {
            return $"{UserID}-{RoleID}";
        }

        #endregion
    }
}
