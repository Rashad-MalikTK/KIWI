namespace KIWI.Models.IpModels
{
    public class Ip_VoucherType
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public int VoucherTypeMasterId { get; set; }

        public bool IsActive { get; set; }

        public int VoucherAccountLedgerId { get; set; }

        public int ServiceAccountLedgerId { get; set; }

        public int DiscountLedgerId { get; set; }

        public int RoundOffLedgerId { get; set; }

        public int OtherServiceAccountLedgerId { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedDate { get; set; }
    }
    public class SRVC_GetVoucherType_Model
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int VoucherTypeMasterId { get; set; }
        public bool IsActive { get; set; }

        public int VoucherAccountLedgerId { get; set; }
        public string VoucherAccountLedgerName { get; set; } = string.Empty;

        public int ServiceAccountLedgerId { get; set; }
        public string ServiceLedgerName { get; set; } = string.Empty;

        public int DiscountLedgerId { get; set; }
        public string DiscountLedgerName { get; set; } = string.Empty;

        public int RoundOffLedgerId { get; set; }
        public string RoundOffLedgerName { get; set; } = string.Empty;

        public int OtherServiceAccountLedgerId { get; set; }
        public string OtherServiceLedgerName { get; set; } = string.Empty;
    }
    public class SRVC_GetVoucherTypeLedgers_Model
    {
        public int VoucherAccountLedgerId { get; set; }
        public int ServiceAccountLedgerId { get; set; }
        public int DiscountLedgerId { get; set; }
        public int RoundOffLedgerId { get; set; }
        public int OtherServiceAccountLedgerId { get; set; }
    }
}
