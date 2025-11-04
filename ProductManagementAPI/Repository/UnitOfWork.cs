using DataAccess.Data;
using ProductManagementAPI.Repository.IRepository;

namespace ProductManagementAPI.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public IProductService Products { get; private set; }
        private readonly ApplicationDbContext _db;

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Products = new ProductService(_db);
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
