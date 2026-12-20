namespace KIWI.Models.IpModels
{
    public class Ip_Ledger
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get ; set ; }
        public int AccountGroupId { get ; set ; }
        public string LedgerKind { get ; set ; }
        public string Phone { get ; set ; }
        public string Email { get ; set ; }
        public string Address { get ; set ; }
        public string State { get ; set ; }
        public string GstNumber { get ; set ; }
        public bool IsActive { get ; set ; }
        public int UserId { get ; set ; }
        public string AccountGroupName { get ; set ; }
    }
    public class SRVC_getLedgerById_Model
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Code { get; set; }
        public int AccountGroupId { get; set; }
        public string AccountGroupName { get; set; } 
        public string LedgerKind { get; set; } 
        public string Phone { get; set; } 
        public string Email { get; set; } 
        public string Address { get; set; } 
        public string State { get; set; } 
        public string GstNumber { get; set; } 
        public bool IsActive { get; set; }
    }
}
