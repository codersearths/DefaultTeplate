
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Exchange.WebServices.Data;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace WebApplication1.Models
{
    public class Emplyee : ICloneable
    {
        #region Constructors

        public Emplyee()
        {
            UserRoles = new List<EmployeeRole>();
        }

        public Emplyee(
            int userID,
            string name,
            string profileName,
            string email,
            string phoneNumber,
            string passwordHash,
            string password,
            DateTime registrationDate,
            DateTime? lastLoginDate,
            int gender,
            string profileImage,
            string dob,
            bool isActive,
            string applicationRoleName,
            int? status,
            int OrgId
            )
        {
            e_id = userID;
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            PasswordHash = passwordHash;
            Password = password;
            RegistrationDate = registrationDate;
            LastLoginDate = lastLoginDate;
            Gender = gender;
            ProfileImage = profileImage;
            DOB = dob;
            IsActive = isActive;
            ApplicationRoleName = applicationRoleName;
            UserRoles = new List<EmployeeRole>();
            status = status;
            org_id = OrgId;
        }

        public Emplyee(Emplyee source)
        {
            e_id = source.e_id;
            Name = source.Name;
            ProfileName = source.ProfileName;
            Email = source.Email;
            PhoneNumber = source.PhoneNumber;
            PasswordHash = source.PasswordHash;
            Password = source.Password;
            RegistrationDate = source.RegistrationDate;
            LastLoginDate = source.LastLoginDate;
            Gender = source.Gender;
            ProfileImage = source.ProfileImage;
            DOB = source.DOB;
            IsActive = source.IsActive;
            ApplicationRoleName = source.ApplicationRoleName;
            UserRoles = new List<EmployeeRole>(source.UserRoles);
            status = source.status;
            org_id = source.org_id;
        }

        #endregion

        #region Properties

        public int e_id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProfileName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int Gender { get; set; }
        public string ProfileImage { get; set; } = string.Empty;
        public string DOB { get; set; } = string.Empty;
        public string ApplicationRoleName { get; set; }  = string.Empty;
        public bool IsActive { get; set; }
        public List<EmployeeRole> UserRoles { get; set; }
        public int? status { get; set; }
        public int org_id { get; set; }

        public object Clone()
        {
            return new Emplyee(
                e_id, Name, ProfileName, Email, PhoneNumber, PasswordHash, Password,
                RegistrationDate, LastLoginDate, Gender, ProfileImage, DOB, IsActive,
                ApplicationRoleName, status, org_id
            );
        }

        public override string ToString()
        {
            return $"{e_id}-{Name}-{Email}-{PhoneNumber}-{PasswordHash}-{Password}";
        }

        #endregion
    }

    public class RoleClaim
    {
        public int RoleClaimID { get; set; }
        public int RoleID { get; set; }
        public int ClaimID { get; set; }
        public bool IsActive { get; set; }
       
        public string RoleName { get; set; } = string.Empty;    
        public string ClaimName { get; set; } = string.Empty;
        public string ClaimGroup { get; set; } = string.Empty; 
    }

    public class UserRole
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool IsVisible { get; set; }
    }

    public class UserMenu
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public int MenuPriority { get; set; }
        public string url { get; set; } = string.Empty;
        public string form_icon { get; set; } = string.Empty;
        public List<UserMenu> Children { get; set; } = new List<UserMenu>();
    }

}
