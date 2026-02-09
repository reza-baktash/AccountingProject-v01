using Base;

namespace Domain.Dto
{
    public class AccountGroupReqDto : AccountGroupDto
    {
        public int CategoryID { get; set; }

    }
    public class AccountGroupResDto : AccountGroupDto
    {
        public int CategoryID { get; set; }
        public string CategoryTitle { get; set; }
        public string CategoryDescription { get; set; }
        public int CategoryTitle_ID { get; set; }
    }
    public class AccountGroupDto : BaseEntity<Guid>
    {
        public int Code { get; set; }
        public string Title { get; set; }
        public Guid? ParentID { get; set; }
        public byte LevelCode { get; set; }
        public List<AccountGroupDto> Children { get; set; } = new List<AccountGroupDto>();

    }
}
