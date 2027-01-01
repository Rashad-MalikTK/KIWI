using System.ComponentModel.DataAnnotations;

namespace KIWI.Models.IpModels
{
    public class Ip_ItemGroup
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        public int UserId { get; set; }

        public DateTime UpdatedDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsActive { get; set; }
        public int BranchId { get; set; }
    }
}
