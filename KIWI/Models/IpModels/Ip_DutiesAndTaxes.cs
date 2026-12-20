using System.ComponentModel.DataAnnotations;

namespace KIWI.Models.IpModels
{
    public class Ip_DutiesAndTaxes
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Code { get; set; }
        public int OutputLedgerId { get; set; }
        public int InputLedgerId { get; set; }
        public int UserId { get; set; }
    }
    public class SRVC_GetDutiesAndTaxes_Model
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int OutputLedgerId { get; set; }
        public int InputLedgerId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string InputLedgerName { get; set; }
        public string OutputLedgerName { get; set; }
    }
}