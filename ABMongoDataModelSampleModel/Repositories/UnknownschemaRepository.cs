using AB.MongoData.Model;
using AB.MongoDataModelSample.Model.Entity;

namespace AB.MongoDataModelSample.Model.Repositories
{
    public class UnknownschemaRepository : GenericMongoDataRepository<Unknownschema, ABMongoDataModelSampleModel>
    {
        public UnknownschemaRepository() : base() { }
    }
}
