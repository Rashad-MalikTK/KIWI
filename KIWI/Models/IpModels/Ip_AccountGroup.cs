namespace KIWI.Models.IpModels
{
    public class Ip_AccountGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int AccountNatureId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int UserId { get; set; }
        public int AccountGroupMasterId { get; set; }
        public int BranchId { get; set; }
    }
}
