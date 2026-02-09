using Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace ACT.AccountGroups
{
    /// <summary>
    /// مشخصات گروه حساب
    /// </summary>
    public class AccountGroup :BaseEntity
    {

        #region Properteis

        [Required]
        public int Code { get; set; }

        [MaxLength(250)]
        [Required]
        public string Title { get; set; }
        public Guid? ParentID { get; set; }

        [Required]
        public byte LevelCode { get; set; }
        public short? ParentCode { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsComparative { get; set; } = false;

        [MaxLength(300)]
        public string TitleLatin { get; set; }
        public int AccountLevelCode { get; set; } = 0;

        #endregion


    }
}
