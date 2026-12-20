using System.ComponentModel.DataAnnotations;

namespace KIWI.Models.IpModels
{
    public class Ip_DesignStyle
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Code { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
        public int UserId { get; set; }
    }
}
