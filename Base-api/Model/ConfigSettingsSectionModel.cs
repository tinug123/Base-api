

using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class ConfigSettingsSectionModel
    {
        public string Connectionstring { get; set; }
    }
    public class LoginModel
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
    public class AuthenticateModel
    {
        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }

        [Required]
        public bool RememberMeflag { get; set; }

    }

    public class EmailModel
    {
        public string? From { get; set; }
        public string? ToEmail { get; set; }
        public string? ModuleName { get; set; }
        public string? Subject { get; set; }
        public string? CC { get; set; }
        public string? BCC { get; set; }
        public string? Body { get; set; }
        public string? Status { get; set; }
        public string? result { get; set; }
        public List<IFormFile>? Attachments { get; set; }
    }
    public class EmailSettingsModel
    {
        public string? Mail { get; set; }
        public string? DisplayName { get; set; }
        public string? Password { get; set; }
        public string? Host { get; set; }
        public int?Port { get; set; }
        public bool SSL { get; set; }
    }
    public class TokenSettings
    {
        public int?ExpiryInHours { get; set; }
    }
    public class UserModel
    {
        public int? Id { get; set; }
        public string? User_Name { get; set; }
        public int? User_Id { get; set; }
        public string? Employee_Name { get; set; }
        public string? Email { get; set; }
        public string? RoleName { get; set; }
        public string? UserPrivileges { get; set; }
        public string? AllPrivileges { get; set; }
        public int? IsFirstLogin { get; set; }
        public string? RoleCode { get; set; }
        public string? Token { get; set; }

        public string? Departmentids { get; set; }

        public string? DepartmentNames { get; set; }
        public DateTime? LastLoginTime { get; set; }
    }
    public class UserWithCredModel
    {
        public int? Id { get; set; }
        public string? User_Name { get; set; }
        public int? User_Id { get; set; }
        public string? Employee_Name { get; set; }
        public string? Email { get; set; }
        public string? RoleName { get; set; }
        public string? UserPrivileges { get; set; }
        public string? AllPrivileges { get; set; }
        public int?IsFirstLogin { get; set; }
        public string? RoleCode { get; set; }
        public byte[]? PasswordHash { get; set; }
        public byte[]? PasswordSalt { get; set; }
        public string? Token { get; set; }
        public string? Departmentids { get; set; }
        public string? DepartmentNames { get; set; }
        public DateTime? LastLoginTime { get; set; }
    }

    public class AppSettings
    {
        public string? Secret { get; set; }
    }
}
