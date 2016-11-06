using AB.MongoData.Model;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AB.MongoDataModelSample.Model.Entity
{
    public class Blogs : IGenericMongoEntity
    {
        public string title { get; set; }
        public string description { get; set; }

        [BsonId]
        public ObjectId _id { get; set; }
        public string _idToString { get { return _id.ToString(); } set { } }
    }
}
