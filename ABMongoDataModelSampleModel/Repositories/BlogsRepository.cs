using AB.MongoData.Model;
using AB.MongoDataModelSample.Model.Entity;

namespace AB.MongoDataModelSample.Model.Repositories
{
    public class BlogsRepository : GenericMongoDataRepository<Blogs, ABMongoDataModelSampleModel>
    {
        public BlogsRepository() : base(typeof(Blogs).Name.ToLower()) { }
    }
}
