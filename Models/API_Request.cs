namespace WebApplication1.Models
{
    public class Employee
    {
        public int EId { get; set; }  // e_id
        public string EmpName { get; set; } = string.Empty;  // emp_name
        public string ECode { get; set; } = string.Empty;  // e_code
        public string EImage { get; set; } = string.Empty;  // e_image
        public string br_name { get; set; } = string.Empty;  // br_name
        public int org_id { get; set; } 
        public int status { get; set; } 
        public int TwoFactorAuth { get; set; }  // dept_id
        public int DesId { get; set; }  // des_id
        public string EMobileNo { get; set; } = string.Empty;  // e_mobileno
        public string EEmail { get; set; } = string.Empty;  // e_email
        public string e_password { get; set; } = string.Empty;
        public List<string> ApplicationRoleName { get; set; } = new List<string>();
        public List<int> RoleId { get; set; } = new List<int>();
        public int type { get; set; }
        public List<RoleClaim> RoleClaims { get; set; } = new List<RoleClaim>();
        public List<UserRoles> UserRoles { get; set; } = new List<UserRoles>();
    }

    public class UserRoles
    {
        public int BranchID { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;

    }



  

}



