namespace ChudoObuv.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
        public bool IsAdmin => RoleName == "Администратор";
        public bool IsManager => RoleName == "Менеджер";
        public bool CanManageOrders => IsAdmin || IsManager;

        public override string ToString()
        {
            return FullName;
        }
    }
}
