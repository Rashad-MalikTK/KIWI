using System.ComponentModel.DataAnnotations;

namespace KIWI.Models.IpModels
{
    public class Ip_Register
    {

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Pincode { get; set; }
        [Required]
        public string Mobile { get; set; }

        [Phone]
        public string AlternateMobile { get; set; }

        [Required]
        public string Adhar { get; set; }
        [Required]
        public int BranchId { get; set; }
    }
    public class UserSession
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public long Mobile { get; set; }
        public int BranchId { get; set; }
        public int CompanyId { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsSuperAdmin { get; set; }
    }
}
