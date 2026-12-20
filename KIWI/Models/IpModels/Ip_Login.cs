using System.ComponentModel.DataAnnotations;

namespace KIWI.Models.IpModels
{
    public class Ip_Login
    {
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool ForceLogin { get; set; }
    }
}
