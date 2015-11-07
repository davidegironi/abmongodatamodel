using AB.MongoData.Model;
using AB.MongoDataModelSample.Model.Repositories;

namespace AB.MongoDataModelSample.Model
{
    public class ABMongoDataModelSampleModel : GenericMongoDataModel
    {
        // Repositories
        public BlogsRepository Blogs { get; protected set; }
        public PostsRepository Posts { get; protected set; }
        public UnknownschemaRepository Unknownschema { get; protected set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        public ABMongoDataModelSampleModel(string mongoConnectionString)
        {
            Initialize(mongoConnectionString);
        }
    }
}
