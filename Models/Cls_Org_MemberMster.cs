namespace WebApplication1.Models
{
    public class Cls_Org_MemberMster
    {
        public int Member_ID { get; set; }
        public int OrgId { get; set; }
        public string Member_Name { get; set; } = string.Empty;
        public string Member_Email_ID { get; set; } = string.Empty;
        public int Role_Id { get; set; }
        public string Password { get; set; } = string.Empty;
        public int Status { get; set; }
        public int IS_Deleted { get; set; }
        public string xml { get; set; } = string.Empty;
        public int Spmode { get; set; }
    }
}
