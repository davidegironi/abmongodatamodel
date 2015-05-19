using AB.MongoData.Model;
using AB.MongoDataModelSample.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AB.MongoDataModelSample.Model.Repositories
{
    public class BlogsRepository : GenericMongoDataRepository<Blogs, ABMongoDataModelSampleModel>
    {
        public BlogsRepository() : base(typeof(Blogs).Name.ToLower()) { }
    }
}
