using Base;
using System.ComponentModel.DataAnnotations;

namespace ACT.AccountGroups
{
    public class AccountGroup :BaseEntity
    {
        [Required]
        public int Code { get; set; }

        [MaxLength(250)]
        [Required]
        public string Title { get; set; }
        public Guid? ParentID { get; set; }

    }
}
