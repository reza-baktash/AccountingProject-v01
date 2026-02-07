namespace ACT.Domain
{
    public interface IRepository<T>
    {
        Task<ResultDto> SaveAsync();

    }

}
