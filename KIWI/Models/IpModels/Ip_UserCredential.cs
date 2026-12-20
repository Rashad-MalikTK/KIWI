namespace KIWI.Models.IpModels
{
    public class Ip_UserCredentialUser
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }

    public class Ip_CredentialCategory
    {
        public string Category { get; set; } = string.Empty;
    }

    public class Ip_CredentialFunction
    {
        public int Id { get; set; }
        public string FunctionName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Head { get; set; } = string.Empty;
    }

    public class Ip_UserCredentialSaveRequest
    {
        public int UserId { get; set; }
        public List<int> PermissionIds { get; set; } = new();
    }
    public class Ip_UserPermission
    {
        public string FunctionName { get; set; } = string.Empty;
        public bool Checked { get; set; }
    }
}
