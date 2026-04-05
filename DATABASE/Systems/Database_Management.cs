using Microsoft.EntityFrameworkCore;

namespace DB_Management{
    public class AppDbContext : DbContext{
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        //has to be better way to make this dynamic?
        //public DbSet<Location_Management.Location> Locations { get; set; } = null!;
    }

    public class GenericRepository<T> where T : class{
        private readonly AppDbContext _db;
        public GenericRepository(AppDbContext db) => _db = db;

        public IQueryable<T> GetAll() => _db.Set<T>();
        public void Add(T entity) => _db.Set<T>().Add(entity);
        public void Save() => _db.SaveChanges();
    }
}