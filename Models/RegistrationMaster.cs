namespace WebApplication1.Models
{
    public class RegistrationMaster
    {
        public int Org_Id { get; set; }
        public string Org_Name { get; set; } =string.Empty;
        public string AccountHolderName { get; set; } =string.Empty;
        public string Email_ID { get; set; } =string.Empty;
        public string MobileNo { get; set; } =string.Empty;
        public string ISDCode { get; set; } =string.Empty;
        public int TwoFactorAuth { get; set; }  // tinyint → byte
        public string Password { get; set; } = string.Empty;
        public int Status { get; set; }
        public int Spmode { get; set; }
    }

    public class VerifyOtp
    {
        public int Org_Id { get; set; }
        public int Org_Member_Id { get; set; } 
        public string Email_ID { get; set; } = string.Empty;
        public int Otp { get; set; } 
        public int Spmode { get; set; }
        public string Password { get; set; } = string.Empty;
    }

    public class Cls_UpdateEmailPassword
    {
        public int OrgId { get; set; }
        public string EmailId { get; set; } = string.Empty;
        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public int Spmode { get; set; }
    }

    public class Cls_GetOrgnaziationDetails
    {
        public int OrgId { get; set; }
        public int status { get; set; }
        public string fromdate { get; set; } = string.Empty;
        public string todate { get; set; } = string.Empty;
        public int Spmode { get; set; }
    }

    public class Cls_GetLogAndDevice
    {
        public int Empid { get; set; }
        public int Org_id { get; set; }
        public string Category { get; set; } = string.Empty;
        public int Spmode { get; set; }
        public int Type { get; set; }
        public string fromdate { get; set; } = string.Empty;
        public string todate { get; set; } = string.Empty;
        public int pageno { get; set; }
        public int pagesize { get; set; }
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public Search search { get; set; } = new Search();
    }
    public class Search
    {
        public string value { get; set; } = string.Empty;
        public bool regex { get; set; } = false;
    }


    public class Cls_GetDeviceDetailsInAccount
    { 
            public int Empid { get; set; }
            public int Org_id { get; set; }
            public string Category { get; set; } = string.Empty;
            public int Spmode { get; set; }
            public int Type { get; set; }
            public string fromdate { get; set; } = string.Empty;
            public string todate { get; set; } = string.Empty;
            public int pageno { get; set; }
            public int pagesize { get; set; }
        }
}
