
namespace StepExpress.Domain.Models.Constants
{
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string Driver = "Driver";

        public const string Staff = Admin + "," + Manager;
    }
}