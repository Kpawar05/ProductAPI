namespace ProductManagementAPI.Repository.IRepository
{
    public interface IUnitOfWork
    {
        IProductService Products { get; }
        void Save();
    }
}
