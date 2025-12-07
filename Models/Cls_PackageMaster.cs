namespace WebApplication1.Models
{
    public class Cls_PackageMaster
    {
        public int PackageId { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public int PackageDuration { get; set; }
        public int Is_Default { get; set; }
        public string PackageDescription { get; set; } = string.Empty;
        public int Status { get; set; }
        public int CreatedBy { get; set; }
        public int Spmode { get; set; }
    }

    public class Cls_Role_Vs_Package
    {
        public string xml { get; set; } = string.Empty;
        public int create_by { get; set; }
        public int spmode { get; set; }
    }
}
