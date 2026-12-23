namespace KIWI.Models.IpModels
{
    public class Ip_Branch
    {
        public int Id {get; set;}
        public string Name { get; set; }
        public string Code { get; set; }
        public string Address { get; set; }
        public string GstNumber { get; set; }
        public string Email { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
    }
}
